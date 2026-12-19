// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    /// <summary>
    /// Поворачивает именованный объект или всю сцену.
    /// </summary>
    public class RotateCommand : ICommand
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="RotateCommand"/>.
        /// </summary>
        /// <param name="target">Имя фигуры, группы или ключевое слово scene.</param>
        /// <param name="angle">Угол поворота в градусах.</param>
        public RotateCommand(string target, double angle)
        {
            Target = target;
            Angle = angle;
        }

        /// <summary>
        /// Получает имя цели или ключевое слово scene.
        /// </summary>
        public string Target { get; }

        /// <summary>
        /// Получает угол поворота в градусах.
        /// </summary>
        public double Angle { get; }

        /// <inheritdoc/>
        public string FriendlyResultMessage => $"Rotated {Target}";

        /// <inheritdoc/>
        public void Apply(Scene scene)
        {
            if (Target == "scene")
            {
                scene.RotateScene(Angle);
            }
            else
            {
                scene.Rotate(Target, Angle);
            }
        }
    }
}
