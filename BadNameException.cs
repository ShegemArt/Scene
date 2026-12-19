// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Возникает, когда в сцене отсутствует объект с указанным именем.
    /// </summary>
    public sealed class BadNameException : CommandException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="BadNameException"/>.
        /// </summary>
        public BadNameException()
            : base("bad name")
        {
        }
    }
}
