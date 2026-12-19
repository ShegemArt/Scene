// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Linq;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;

    /// <summary>
    /// Разбирает команду объединения фигур в группу.
    /// </summary>
    public class GroupCommandBuilder : ICommandBuilder
    {
        private static readonly Regex Pattern = new Regex($@"\A\s*group\s+(?<child>{CommandSyntax.Name})(?:\s*,\s*(?<child>{CommandSyntax.Name}))*\s+as\s+(?<name>{CommandSyntax.Name})\s*\z");

        /// <inheritdoc/>
        public bool IsCommandReady => ParsedCommand != null;

        private ICommand ParsedCommand { get; set; }

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            ParsedCommand = null;
            Match match = CommandSyntax.Match(Pattern, line);
            var childNames = match.Groups["child"].Captures.Select(capture => capture.Value);
            ParsedCommand = new GroupCommand(match.Groups["name"].Value, childNames);
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            return ParsedCommand ?? throw new InvalidOperationException("Команда ещё не разобрана.");
        }
    }
}
