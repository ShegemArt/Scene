// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;

    /// <summary>
    /// Разбирает команду переноса.
    /// </summary>
    public class MoveCommandBuilder : ICommandBuilder
    {
        private static readonly Regex Pattern = new Regex($@"\A\s*move\s+(?<target>{CommandSyntax.Name})\s+{CommandSyntax.Point}\s*\z");

        /// <inheritdoc/>
        public bool IsCommandReady => ParsedCommand != null;

        private ICommand ParsedCommand { get; set; }

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            ParsedCommand = null;
            Match match = CommandSyntax.Match(Pattern, line);
            ParsedCommand = new MoveCommand(match.Groups["target"].Value, CommandSyntax.ReadPoint(match));
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            return ParsedCommand ?? throw new InvalidOperationException("Команда ещё не разобрана.");
        }
    }
}
