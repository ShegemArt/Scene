// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    /// <summary>
    /// Удаляет именованный объект или очищает сцену.
    /// </summary>
    public class DeleteCommand : ICommand
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="DeleteCommand"/>.
        /// </summary>
        /// <param name="target">Имя фигуры, группы или ключевое слово scene.</param>
        public DeleteCommand(string target)
        {
            Target = target;
        }

        /// <summary>
        /// Получает имя цели или ключевое слово scene.
        /// </summary>
        public string Target { get; }

        /// <inheritdoc/>
        public string FriendlyResultMessage => $"Deleted {Target}";

        /// <inheritdoc/>
        public void Apply(Scene scene)
        {
            if (Target == "scene")
            {
                scene.DeleteScene();
            }
            else
            {
                scene.Delete(Target);
            }
        }
    }
}
