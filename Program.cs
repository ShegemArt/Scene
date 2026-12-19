// Исходный файл проекта Scene2d.

namespace Scene2d
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Linq;
    using System.Runtime.InteropServices;
    using Scene2d.CommandBuilders;
    using Scene2d.Exceptions;

    /// <summary>
    /// Читает команды и сохраняет изображение сцены.
    /// </summary>
    internal class Program
    {
        private const string OutputFileName = "scene.png";
        private const int MaxCanvasSide = 16384;
        private const int MaxCanvasPixels = 16777_216;

        /// <summary>
        /// Запускает обработку команд сцены.
        /// </summary>
        /// <param name="args">Аргументы запуска.</param>
        internal static void Main(string[] args)
        {
            Console.WriteLine("Starting scene application...");

            CommandProducer commandProducer = new CommandProducer();
            Scene scene = new Scene();

            bool readCommandsFromFile = args.Length > 0;

            IEnumerable<string> commands;
            try
            {
                commands = readCommandsFromFile ? ReadCommandsFromFile(args[0]) : ReadCommandsFromUserInput();
            }
            catch (Exception exception) when (readCommandsFromFile && exception is
                IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                Console.Error.WriteLine($"error opening input file '{args[0]}': {exception.Message}");
                Environment.ExitCode = 1;
                return;
            }

            bool drawSceneOnEveryCommand = !readCommandsFromFile;
            int lineNumber = 0;

            foreach (string commandLine in commands)
            {
                lineNumber++;
                if (string.IsNullOrWhiteSpace(commandLine))
                {
                    break;
                }

                try
                {
                    AppendCommandLine(commandProducer, commandLine, lineNumber);

                    if (commandProducer.IsCommandReady)
                    {
                        var command = commandProducer.GetCommand();
                        command.Apply(scene);

                        Console.WriteLine(command.FriendlyResultMessage);

                        if (drawSceneOnEveryCommand)
                        {
                            DrawScene(scene);
                        }
                    }
                }
                catch (CommandException exception)
                {
                    WriteCommandError(lineNumber, exception);
                }
            }

            try
            {
                commandProducer.CompleteInput();
            }
            catch (CommandParseException exception)
            {
                WriteCommandError(lineNumber, exception);
            }

            if (!drawSceneOnEveryCommand)
            {
                DrawScene(scene);
            }

            Console.WriteLine("Commands processing complete.");
        }

        private static void AppendCommandLine(CommandProducer producer, string line, int lineNumber)
        {
            try
            {
                producer.AppendLine(line);
            }
            catch (UnexpectedEndOfPolygonException exception)
            {
                WriteCommandError(lineNumber, exception);

                producer.AppendLine(line);
            }
        }

        private static void WriteCommandError(int lineNumber, CommandException exception)
        {
            Console.WriteLine($"error in line {lineNumber}: {exception.Message}");
        }

        private static IEnumerable<string> ReadCommandsFromFile(string input)
        {
            Console.WriteLine("Reading commands from input file " + input);

            return File.ReadAllLines(input);
        }

        private static IEnumerable<string> ReadCommandsFromUserInput()
        {
            while (true)
            {
                Console.WriteLine("Enter a command or press Enter to exit");
                Console.Write("> ");

                string line = Console.ReadLine();
                if (line == null)
                {
                    break;
                }

                yield return line;
            }
        }

        private static void DrawScene(Scene scene)
        {
            var figures = scene.ListDrawableFigures();
            var area = figures.Any() ? scene.CalculateSceneCircumscribingRectangle() : default;
            double width = Math.Ceiling(Math.Abs(area.Vertex1.X - area.Vertex2.X)) + 1;
            double height = Math.Ceiling(Math.Abs(area.Vertex1.Y - area.Vertex2.Y)) + 1;
            if (!double.IsFinite(width) || !double.IsFinite(height)
                || width > MaxCanvasSide || height > MaxCanvasSide || width * height > MaxCanvasPixels)
            {
                Console.Error.WriteLine($"error saving {OutputFileName}: canvas dimensions exceed the supported limits.");
                return;
            }

            var origin = new ScenePoint
            {
                X = Math.Min(area.Vertex1.X, area.Vertex2.X),
                Y = Math.Min(area.Vertex1.Y, area.Vertex2.Y),
            };

            try
            {
                using var image = new Bitmap((int)width, (int)height);
                using (Graphics drawing = Graphics.FromImage(image))
                {
                    using (var bg = new SolidBrush(Color.DarkGray))
                    {
                        drawing.FillRectangle(bg, 0, 0, image.Width, image.Height);
                    }

                    drawing.SmoothingMode = SmoothingMode.AntiAlias;
                    drawing.InterpolationMode = InterpolationMode.HighQualityBilinear;

                    foreach (var figure in figures)
                    {
                        figure.Draw(origin, drawing);
                    }
                }

                SaveSceneImage(image);
                Console.WriteLine("The scene has been saved to " + OutputFileName);
            }
            catch (Exception exception) when (exception is
                IOException or UnauthorizedAccessException or ArgumentException or ExternalException or OutOfMemoryException)
            {
                Console.Error.WriteLine($"error saving {OutputFileName}: {exception.Message}");
            }
        }

        private static void SaveSceneImage(Image image)
        {
            string temporaryFileName = Path.GetRandomFileName();
            var output = new FileStream(temporaryFileName, FileMode.CreateNew, FileAccess.Write);
            try
            {
                using (output)
                {
                    image.Save(output, ImageFormat.Png);
                }

                File.Move(temporaryFileName, OutputFileName, overwrite: true);
            }
            finally
            {
                File.Delete(temporaryFileName);
            }
        }
    }
}
