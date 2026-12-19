// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;

    /// <summary>
    /// Разбирает команду копирования.
    /// </summary>
    public class CopyCommandBuilder : ICommandBuilder
    {
        private static readonly Regex Pattern = new Regex($@"\A\s*copy\s+(?<source>{CommandSyntax.Name})\s+to\s+(?<name>{CommandSyntax.Name})\s*\z");

        /// <inheritdoc/>
        public bool IsCommandReady => ParsedCommand != null;

        private ICommand ParsedCommand { get; set; }

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            ParsedCommand = null;
            Match match = CommandSyntax.Match(Pattern, line);
            ParsedCommand = new CopyCommand(match.Groups["source"].Value, match.Groups["name"].Value);
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            return ParsedCommand ?? throw new InvalidOperationException("Команда ещё не разобрана.");
        }
    }
}
