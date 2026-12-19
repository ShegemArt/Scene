// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;
    using Scene2d.Exceptions;
    using Scene2d.Figures;

    /// <summary>
    /// Разбирает команду добавления прямоугольника.
    /// </summary>
    public class AddRectangleCommandBuilder : ICommandBuilder
    {
        private static readonly Regex Pattern = new Regex($@"\A\s*add\s+rectangle\s+(?<name>{CommandSyntax.Name})\s+{CommandSyntax.Point}\s*{CommandSyntax.Point}\s*\z");

        /// <inheritdoc/>
        public bool IsCommandReady => ParsedCommand != null;

        private ICommand ParsedCommand { get; set; }

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            ParsedCommand = null;
            Match match = CommandSyntax.Match(Pattern, line);
            ScenePoint first = CommandSyntax.ReadPoint(match);
            ScenePoint second = CommandSyntax.ReadPoint(match, 1);

            if (first.X == second.X || first.Y == second.Y)
            {
                throw new BadRectanglePointException();
            }

            ParsedCommand = new AddFigureCommand(match.Groups["name"].Value, new RectangleFigure(first, second));
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            return ParsedCommand ?? throw new InvalidOperationException("Команда ещё не разобрана.");
        }
    }
}
