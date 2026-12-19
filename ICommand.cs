// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    /// <summary>
    /// Операция над сценой.
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Получает сообщение о результате выполнения команды.
        /// </summary>
        string FriendlyResultMessage { get; }

        /// <summary>
        /// Выполняет команду над сценой.
        /// </summary>
        /// <param name="scene">Сцена, к которой применяется команда.</param>
        void Apply(Scene scene);
    }
}
