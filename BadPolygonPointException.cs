// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Возникает при повторе вершины или пересечении сторон многоугольника.
    /// </summary>
    public sealed class BadPolygonPointException : CommandParseException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BadPolygonPointException"/>.
        /// </summary>
        public BadPolygonPointException()
            : base("bad polygon point")
        {
        }
    }
}
