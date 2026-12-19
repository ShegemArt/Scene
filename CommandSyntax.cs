// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System.Globalization;
    using System.Text.RegularExpressions;
    using Scene2d.Exceptions;

    /// <summary>
    /// Определяет общий синтаксис имён, чисел и точек в командах.
    /// </summary>
    internal static class CommandSyntax
    {
        /// <summary>
        /// Допустимые символы имени фигуры или группы.
        /// </summary>
        internal const string Name = @"[\p{L}\p{Nd}_-]+";

        /// <summary>
        /// Запись числа с необязательным знаком, дробной частью и показателем степени.
        /// </summary>
        internal const string Number = @"[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?";

        /// <summary>
        /// Пара координат с именованными группами x и y.
        /// </summary>
        internal const string Point = @"\(\s*(?<x>" + Number + @")\s*,\s*(?<y>" + Number + @")\s*\)";

        /// <summary>
        /// Сопоставляет строку с форматом команды.
        /// </summary>
        /// <param name="pattern">Шаблон команды.</param>
        /// <param name="line">Строка для разбора.</param>
        /// <returns>Результат сопоставления.</returns>
        /// <exception cref="BadFormatException">Строка не соответствует шаблону.</exception>
        internal static Match Match(Regex pattern, string line)
        {
            Match match = pattern.Match(line);
            return match.Success ? match : throw new BadFormatException();
        }

        /// <summary>
        /// Читает конечное число с точкой в качестве десятичного разделителя.
        /// </summary>
        /// <param name="text">Текст числа.</param>
        /// <returns>Значение числа.</returns>
        /// <exception cref="BadFormatException">Значение не является конечным числом.</exception>
        internal static double ReadNumber(string text)
        {
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                || !double.IsFinite(value))
            {
                throw new BadFormatException();
            }

            return value;
        }

        /// <summary>
        /// Читает одну пару координат из совпадения с шаблоном.
        /// </summary>
        /// <param name="match">Совпадение, содержащее пары координат.</param>
        /// <param name="index">Порядковый номер точки, начиная с нуля.</param>
        /// <returns>Координаты точки сцены.</returns>
        internal static ScenePoint ReadPoint(Match match, int index = 0)
        {
            return new ScenePoint(
                ReadNumber(match.Groups["x"].Captures[index].Value),
                ReadNumber(match.Groups["y"].Captures[index].Value));
        }
    }
}
