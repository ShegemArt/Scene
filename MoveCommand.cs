// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    /// <summary>
    /// Переносит именованный объект или всю сцену.
    /// </summary>
    public class MoveCommand : ICommand
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MoveCommand"/>.
        /// </summary>
        /// <param name="target">Имя фигуры, группы или ключевое слово scene.</param>
        /// <param name="vector">Вектор переноса.</param>
        public MoveCommand(string target, ScenePoint vector)
        {
            Target = target;
            Vector = vector;
        }

        /// <summary>
        /// Получает имя цели или ключевое слово scene.
        /// </summary>
        public string Target { get; }

        /// <summary>
        /// Получает вектор переноса.
        /// </summary>
        public ScenePoint Vector { get; }

        /// <inheritdoc/>
        public string FriendlyResultMessage => $"Moved {Target}";

        /// <inheritdoc/>
        public void Apply(Scene scene)
        {
            if (Target == "scene")
            {
                scene.MoveScene(Vector);
            }
            else
            {
                scene.Move(Target, Vector);
            }
        }
    }
}
