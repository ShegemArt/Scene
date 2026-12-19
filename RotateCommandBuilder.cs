// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;

    /// <summary>
    /// Разбирает команду поворота.
    /// </summary>
    public class RotateCommandBuilder : ICommandBuilder
    {
        private static readonly Regex Pattern = new Regex($@"\A\s*rotate\s+(?<target>{CommandSyntax.Name})\s+(?<angle>{CommandSyntax.Number})\s*\z");

        /// <inheritdoc/>
        public bool IsCommandReady => ParsedCommand != null;

        private ICommand ParsedCommand { get; set; }

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            ParsedCommand = null;
            Match match = CommandSyntax.Match(Pattern, line);
            double angle = CommandSyntax.ReadNumber(match.Groups["angle"].Value);
            ParsedCommand = new RotateCommand(match.Groups["target"].Value, angle);
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            return ParsedCommand ?? throw new InvalidOperationException("Команда ещё не разобрана.");
        }
    }
}
