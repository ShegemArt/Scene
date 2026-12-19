// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    /// <summary>
    /// Отражает именованный объект или всю сцену.
    /// </summary>
    public class ReflectCommand : ICommand
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="ReflectCommand"/>.
        /// </summary>
        /// <param name="target">Имя фигуры, группы или ключевое слово scene.</param>
        /// <param name="orientation">Направление оси отражения.</param>
        public ReflectCommand(string target, ReflectOrientation orientation)
        {
            Target = target;
            Orientation = orientation;
        }

        /// <summary>
        /// Получает имя цели или ключевое слово scene.
        /// </summary>
        public string Target { get; }

        /// <summary>
        /// Получает направление оси отражения.
        /// </summary>
        public ReflectOrientation Orientation { get; }

        /// <inheritdoc/>
        public string FriendlyResultMessage => $"Reflected {Target}";

        /// <inheritdoc/>
        public void Apply(Scene scene)
        {
            if (Target == "scene")
            {
                scene.ReflectScene(Orientation);
            }
            else
            {
                scene.Reflect(Target, Orientation);
            }
        }
    }
}
