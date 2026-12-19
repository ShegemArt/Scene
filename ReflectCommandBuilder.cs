// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;

    /// <summary>
    /// Разбирает команду отражения.
    /// </summary>
    public class ReflectCommandBuilder : ICommandBuilder
    {
        private static readonly Regex Pattern = new Regex($@"\A\s*reflect\s+(?<direction>vertically|horizontally)\s+(?<target>{CommandSyntax.Name})\s*\z");

        /// <inheritdoc/>
        public bool IsCommandReady => ParsedCommand != null;

        private ICommand ParsedCommand { get; set; }

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            ParsedCommand = null;
            Match match = CommandSyntax.Match(Pattern, line);
            ReflectOrientation orientation = match.Groups["direction"].Value == "vertically"
                ? ReflectOrientation.Vertical
                : ReflectOrientation.Horizontal;
            ParsedCommand = new ReflectCommand(match.Groups["target"].Value, orientation);
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            return ParsedCommand ?? throw new InvalidOperationException("Команда ещё не разобрана.");
        }
    }
}
