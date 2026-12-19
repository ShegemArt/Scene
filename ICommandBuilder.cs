// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using Scene2d.Commands;

    /// <summary>
    /// Пошагово разбирает текстовую команду.
    /// </summary>
    public interface ICommandBuilder
    {
        /// <summary>
        /// Получает значение, показывающее, готова ли команда.
        /// </summary>
        bool IsCommandReady { get; }

        /// <summary>
        /// Передаёт очередную строку в разборщик.
        /// </summary>
        /// <param name="line">Строка команды.</param>
        void AppendLine(string line);

        /// <summary>
        /// Получает результат разбора.
        /// </summary>
        /// <returns>Команда для выполнения.</returns>
        ICommand GetCommand();
    }
}
