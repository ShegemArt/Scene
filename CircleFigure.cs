// Исходный файл проекта Scene2d.

namespace Scene2d.Figures
{
    using System.Drawing;

    /// <summary>
    /// Окружность, заданная центром и радиусом.
    /// </summary>
    public class CircleFigure : IFigure
    {
        private readonly double _radius;
        private ScenePoint _center;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CircleFigure"/>.
        /// </summary>
        /// <param name="center">Центр окружности.</param>
        /// <param name="radius">Радиус окружности.</param>
        public CircleFigure(ScenePoint center, double radius)
        {
            _center = center;
            _radius = radius;
        }

        /// <summary>
        /// Вычисляет границы окружности по крайним координатам вдоль обеих осей.
        /// </summary>
        /// <returns>Верхний левый и нижний правый углы описывающего квадрата.</returns>
        public SceneRectangle CalculateCircumscribingRectangle()
        {
            return new SceneRectangle
            {
                Vertex1 = new ScenePoint(_center.X - _radius, _center.Y - _radius),
                Vertex2 = new ScenePoint(_center.X + _radius, _center.Y + _radius),
            };
        }

        /// <summary>
        /// Создаёт независимую окружность с тем же центром и радиусом.
        /// </summary>
        /// <returns>Копия окружности.</returns>
        public object Clone()
        {
            return new CircleFigure(_center, _radius);
        }

        /// <summary>
        /// Рисует контур окружности.
        /// </summary>
        /// <param name="origin">Координаты верхнего левого угла изображения в сцене.</param>
        /// <param name="drawing">Поверхность для рисования.</param>
        public void Draw(ScenePoint origin, Graphics drawing)
        {
            using (var pen = new Pen(Color.Green))
            {
                drawing.DrawEllipse(
                    pen,
                    (float)(_center.X - _radius - origin.X),
                    (float)(_center.Y - _radius - origin.Y),
                    (float)(_radius * 2),
                    (float)(_radius * 2));
            }
        }

        /// <summary>
        /// Сдвигает центр окружности на заданный вектор.
        /// </summary>
        /// <param name="vector">Вектор переноса.</param>
        public void Move(ScenePoint vector)
        {
            _center += vector;
        }

        /// <summary>
        /// Отражает окружность относительно оси, проходящей через её центр.
        /// </summary>
        /// <param name="orientation">Направление оси отражения.</param>
        public void Reflect(ReflectOrientation orientation)
        {
            // Окружность симметрична относительно любой прямой, проходящей через её центр.
        }

        /// <summary>
        /// Поворачивает окружность вокруг её центра.
        /// </summary>
        /// <param name="angle">Угол поворота в градусах.</param>
        public void Rotate(double angle)
        {
            // Поворот вокруг центра сохраняет его положение и радиус окружности.
        }
    }
}
