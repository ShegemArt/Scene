// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Возникает, когда имя уже занято фигурой или группой.
    /// </summary>
    public sealed class NameAlreadyExistsException : CommandException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="NameAlreadyExistsException"/>.
        /// </summary>
        public NameAlreadyExistsException()
            : base("name does already exist")
        {
        }
    }
}
