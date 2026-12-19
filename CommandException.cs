// Исходный файл проекта Scene2d.

namespace Scene2d.Exceptions
{
    using System;

    /// <summary>
    /// Представляет ошибку при разборе или выполнении команды сцены.
    /// </summary>
    public class CommandException : ArgumentException
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CommandException"/>.
        /// </summary>
        /// <param name="message">Сообщение для пользователя.</param>
        public CommandException(string message)
            : base(message)
        {
        }
    }
}
