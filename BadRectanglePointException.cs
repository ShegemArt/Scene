// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Возникает, когда две точки не образуют прямоугольник.
    /// </summary>
    public sealed class BadRectanglePointException : CommandParseException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BadRectanglePointException"/>.
        /// </summary>
        public BadRectanglePointException()
            : base("bad rectangle point")
        {
        }
    }
}
