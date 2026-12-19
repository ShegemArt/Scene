// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Возникает, если ввод или новая команда прерывают многоугольник до end polygon.
    /// </summary>
    public class UnexpectedEndOfPolygonException : CommandParseException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="UnexpectedEndOfPolygonException"/>.
        /// </summary>
        public UnexpectedEndOfPolygonException()
            : base("unexpected end of polygon")
        {
        }
    }
}
