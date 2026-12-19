// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    using System;

    /// <summary>
    /// Подготавливает координаты описывающего прямоугольника для печати.
    /// </summary>
    public class PrintCircumscribingRectangleCommand : ICommand
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="PrintCircumscribingRectangleCommand"/>.
        /// </summary>
        /// <param name="target">Имя фигуры, группы или ключевое слово scene.</param>
        public PrintCircumscribingRectangleCommand(string target)
        {
            Target = target;
        }

        /// <summary>
        /// Получает имя цели или ключевое слово scene.
        /// </summary>
        public string Target { get; }

        /// <inheritdoc/>
        public string FriendlyResultMessage { get; private set; }

        /// <inheritdoc/>
        public void Apply(Scene scene)
        {
            SceneRectangle bounds = Target == "scene"
                ? scene.CalculateSceneCircumscribingRectangle()
                : scene.CalculateCircumscribingRectangle(Target);

            FriendlyResultMessage = FormattableString.Invariant(
                $"({bounds.Vertex1.X}, {bounds.Vertex1.Y}) ({bounds.Vertex2.X}, {bounds.Vertex2.Y})");
        }
    }
}
