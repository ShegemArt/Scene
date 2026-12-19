// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Возникает, когда радиус окружности меньше нуля или равен нулю.
    /// </summary>
    public sealed class BadCircleRadiusException : CommandParseException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BadCircleRadiusException"/>.
        /// </summary>
        public BadCircleRadiusException()
            : base("bad circle radius")
        {
        }
    }
}
