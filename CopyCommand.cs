// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    /// <summary>
    /// Копирует именованный объект или всю сцену.
    /// </summary>
    public class CopyCommand : ICommand
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CopyCommand"/>.
        /// </summary>
        /// <param name="sourceName">Имя исходного объекта или ключевое слово scene.</param>
        /// <param name="copyName">Имя копии.</param>
        public CopyCommand(string sourceName, string copyName)
        {
            SourceName = sourceName;
            CopyName = copyName;
        }

        /// <summary>
        /// Получает имя источника или ключевое слово scene.
        /// </summary>
        public string SourceName { get; }

        /// <summary>
        /// Получает имя копии.
        /// </summary>
        public string CopyName { get; }

        /// <inheritdoc/>
        public string FriendlyResultMessage => $"Copied {SourceName} to {CopyName}";

        /// <inheritdoc/>
        public void Apply(Scene scene)
        {
            if (SourceName == "scene")
            {
                scene.CopyScene(CopyName);
            }
            else
            {
                scene.Copy(SourceName, CopyName);
            }
        }
    }
}
