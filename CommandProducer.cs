// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;
    using Scene2d.Exceptions;

    /// <summary>
    /// Выбирает разборщик команды и передаёт ему входные строки.
    /// </summary>
    public class CommandProducer : ICommandBuilder
    {
        private static readonly Dictionary<Regex, Func<ICommandBuilder>> Commands =
            new Dictionary<Regex, Func<ICommandBuilder>>
            {
                { new Regex(@"\A\s*add\s+rectangle(?=\s|\z)"), () => new AddRectangleCommandBuilder() },
                { new Regex(@"\A\s*add\s+circle(?=\s|\z)"), () => new AddCircleCommandBuilder() },
                { new Regex(@"\A\s*add\s+polygon(?=\s|\z)"), () => new AddPolygonCommandBuilder() },
                { new Regex(@"\A\s*group(?=\s|\z)"), () => new GroupCommandBuilder() },
                { new Regex(@"\A\s*move(?=\s|\z)"), () => new MoveCommandBuilder() },
                { new Regex(@"\A\s*rotate(?=\s|\z)"), () => new RotateCommandBuilder() },
                { new Regex(@"\A\s*reflect(?=\s|\z)"), () => new ReflectCommandBuilder() },
                { new Regex(@"\A\s*copy(?=\s|\z)"), () => new CopyCommandBuilder() },
                { new Regex(@"\A\s*delete(?=\s|\z)"), () => new DeleteCommandBuilder() },
                { new Regex(@"\A\s*print(?=\s|\z)"), () => new PrintCircumscribingRectangleCommandBuilder() },
            };

        private ICommandBuilder _currentBuilder;
        private bool _skippingRejectedPolygon;

        /// <inheritdoc/>
        public bool IsCommandReady => _currentBuilder?.IsCommandReady == true;

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            ArgumentNullException.ThrowIfNull(line);
            int commentIndex = line.IndexOf('#');
            if (commentIndex >= 0)
            {
                line = line[..commentIndex];
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                return;
            }

            if (IsCommandReady)
            {
                throw new InvalidOperationException("Сначала получите готовую команду.");
            }

            Func<ICommandBuilder> factory = FindFactory(line);
            if (factory != null)
            {
                CompleteInput();
            }
            else if (_skippingRejectedPolygon)
            {
                _skippingRejectedPolygon = !AddPolygonCommandBuilder.IsEndLine(line);
                return;
            }

            _currentBuilder ??= factory?.Invoke() ?? throw new BadFormatException();
            try
            {
                _currentBuilder.AppendLine(line);
            }
            catch (CommandParseException)
            {
                _skippingRejectedPolygon = _currentBuilder is AddPolygonCommandBuilder
                    && !AddPolygonCommandBuilder.IsEndLine(line);
                _currentBuilder = null;
                throw;
            }
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            if (_currentBuilder == null)
            {
                return null;
            }

            var command = _currentBuilder.GetCommand();
            _currentBuilder = null;

            return command;
        }

        /// <summary>
        /// Проверяет, что к завершению ввода многоугольник закрыт командой end polygon.
        /// </summary>
        /// <exception cref="UnexpectedEndOfPolygonException">Ввод закончился внутри многоугольника.</exception>
        public void CompleteInput()
        {
            _skippingRejectedPolygon = false;
            if (_currentBuilder is AddPolygonCommandBuilder && !IsCommandReady)
            {
                _currentBuilder = null;
                throw new UnexpectedEndOfPolygonException();
            }
        }

        private static Func<ICommandBuilder> FindFactory(string line)
        {
            foreach (var pair in Commands)
            {
                if (pair.Key.IsMatch(line))
                {
                    return pair.Value;
                }
            }

            return null;
        }
    }
}
