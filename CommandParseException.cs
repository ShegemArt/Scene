// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    /// <summary>
    /// Представляет ошибку в тексте или параметрах команды.
    /// </summary>
    public class CommandParseException : CommandException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CommandParseException"/>.
        /// </summary>
        /// <param name="message">Сообщение об ошибке в формате задания.</param>
        public CommandParseException(string message)
            : base(message)
        {
        }
    }
}
