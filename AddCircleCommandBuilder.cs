// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;
    using Scene2d.Exceptions;
    using Scene2d.Figures;

    /// <summary>
    /// Разбирает команду добавления окружности.
    /// </summary>
    public class AddCircleCommandBuilder : ICommandBuilder
    {
        private static readonly Regex Pattern = new Regex($@"\A\s*add\s+circle\s+(?<name>{CommandSyntax.Name})\s+{CommandSyntax.Point}\s+radius\s+(?<radius>{CommandSyntax.Number})\s*\z");

        /// <inheritdoc/>
        public bool IsCommandReady => ParsedCommand != null;

        private ICommand ParsedCommand { get; set; }

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            ParsedCommand = null;
            Match match = CommandSyntax.Match(Pattern, line);
            double radius = CommandSyntax.ReadNumber(match.Groups["radius"].Value);
            if (radius <= 0)
            {
                throw new BadCircleRadiusException();
            }

            ScenePoint center = CommandSyntax.ReadPoint(match);
            ParsedCommand = new AddFigureCommand(match.Groups["name"].Value, new CircleFigure(center, radius));
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            return ParsedCommand ?? throw new InvalidOperationException("Команда ещё не разобрана.");
        }
    }
}
