// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Возникает, когда у многоугольника меньше трёх вершин.
    /// </summary>
    public sealed class BadPolygonPointNumberException : CommandParseException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BadPolygonPointNumberException"/>.
        /// </summary>
        public BadPolygonPointNumberException()
            : base("bad polygon point number")
        {
        }
    }
}
