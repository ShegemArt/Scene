// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Возникает, когда формат команды не удалось распознать.
    /// </summary>
    public class BadFormatException : CommandParseException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BadFormatException"/>.
        /// </summary>
        public BadFormatException()
            : base("bad format")
        {
        }
    }
}
