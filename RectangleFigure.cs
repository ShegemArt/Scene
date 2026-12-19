// Исходный файл проекта Scene2d.

namespace Scene2d.Figures
{
    using System;
    using System.Drawing;

    /// <summary>
    /// Прямоугольник, заданный четырьмя вершинами в порядке обхода.
    /// </summary>
    public class RectangleFigure : IFigure
    {
        private ScenePoint _point1;
        private ScenePoint _point2;
        private ScenePoint _point3;
        private ScenePoint _point4;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="RectangleFigure"/>.
        /// Стороны исходного прямоугольника параллельны осям координат.
        /// </summary>
        /// <param name="point1">Первая вершина диагонали.</param>
        /// <param name="point2">Вторая вершина диагонали.</param>
        public RectangleFigure(ScenePoint point1, ScenePoint point2)
        {
            _point1 = point1;
            _point2 = new ScenePoint(point2.X, point1.Y);
            _point3 = point2;
            _point4 = new ScenePoint(point1.X, point2.Y);
        }

        private RectangleFigure(ScenePoint point1, ScenePoint point2, ScenePoint point3, ScenePoint point4)
        {
            _point1 = point1;
            _point2 = point2;
            _point3 = point3;
            _point4 = point4;
        }

        /// <summary>
        /// Создаёт независимую копию прямоугольника со всеми текущими вершинами.
        /// </summary>
        /// <returns>Копия прямоугольника.</returns>
        public object Clone()
        {
            return new RectangleFigure(_point1, _point2, _point3, _point4);
        }

        /// <summary>
        /// Находит минимальный прямоугольник со сторонами вдоль осей, охватывающий все вершины фигуры.
        /// </summary>
        /// <returns>Верхний левый и нижний правый углы описывающего прямоугольника.</returns>
        public SceneRectangle CalculateCircumscribingRectangle()
        {
            double minX = Math.Min(Math.Min(_point1.X, _point2.X), Math.Min(_point3.X, _point4.X));
            double minY = Math.Min(Math.Min(_point1.Y, _point2.Y), Math.Min(_point3.Y, _point4.Y));
            double maxX = Math.Max(Math.Max(_point1.X, _point2.X), Math.Max(_point3.X, _point4.X));
            double maxY = Math.Max(Math.Max(_point1.Y, _point2.Y), Math.Max(_point3.Y, _point4.Y));

            return new SceneRectangle
            {
                Vertex1 = new ScenePoint(minX, minY),
                Vertex2 = new ScenePoint(maxX, maxY),
            };
        }

        /// <summary>
        /// Сдвигает все вершины на один вектор.
        /// </summary>
        /// <param name="vector">Вектор переноса.</param>
        public void Move(ScenePoint vector)
        {
            _point1 += vector;
            _point2 += vector;
            _point3 += vector;
            _point4 += vector;
        }

        /// <summary>
        /// Поворачивает прямоугольник вокруг середины его диагонали.
        /// </summary>
        /// <param name="angle">Угол в градусах. Положительный угол задаёт поворот по часовой стрелке на изображении.</param>
        public void Rotate(double angle)
        {
            ScenePoint center = CalculateCenter();
            double radians = (angle % 360.0) * (Math.PI / 180.0);
            double cos = Math.Cos(radians);
            double sin = Math.Sin(radians);

            _point1 = RotatePoint(_point1, center, cos, sin);
            _point2 = RotatePoint(_point2, center, cos, sin);
            _point3 = RotatePoint(_point3, center, cos, sin);
            _point4 = RotatePoint(_point4, center, cos, sin);
        }

        /// <summary>
        /// Отражает прямоугольник относительно выбранной оси через его центр.
        /// </summary>
        /// <param name="orientation">Направление оси отражения.</param>
        /// <exception cref="ArgumentOutOfRangeException">Передано неизвестное направление оси.</exception>
        public void Reflect(ReflectOrientation orientation)
        {
            ScenePoint center = CalculateCenter();

            switch (orientation)
            {
                case ReflectOrientation.Horizontal:
                    _point1.Y = ReflectCoordinate(_point1.Y, center.Y);
                    _point2.Y = ReflectCoordinate(_point2.Y, center.Y);
                    _point3.Y = ReflectCoordinate(_point3.Y, center.Y);
                    _point4.Y = ReflectCoordinate(_point4.Y, center.Y);
                    break;

                case ReflectOrientation.Vertical:
                    _point1.X = ReflectCoordinate(_point1.X, center.X);
                    _point2.X = ReflectCoordinate(_point2.X, center.X);
                    _point3.X = ReflectCoordinate(_point3.X, center.X);
                    _point4.X = ReflectCoordinate(_point4.X, center.X);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(orientation));
            }
        }

        /// <summary>
        /// Рисует контур прямоугольника со смещением к началу изображения.
        /// </summary>
        /// <param name="origin">Координаты верхнего левого угла изображения в сцене.</param>
        /// <param name="drawing">Поверхность для рисования.</param>
        public void Draw(ScenePoint origin, Graphics drawing)
        {
            using (var pen = new Pen(Color.Blue))
            {
                drawing.DrawLine(
                    pen,
                    (float)(_point1.X - origin.X),
                    (float)(_point1.Y - origin.Y),
                    (float)(_point2.X - origin.X),
                    (float)(_point2.Y - origin.Y));

                drawing.DrawLine(
                    pen,
                    (float)(_point2.X - origin.X),
                    (float)(_point2.Y - origin.Y),
                    (float)(_point3.X - origin.X),
                    (float)(_point3.Y - origin.Y));

                drawing.DrawLine(
                    pen,
                    (float)(_point3.X - origin.X),
                    (float)(_point3.Y - origin.Y),
                    (float)(_point4.X - origin.X),
                    (float)(_point4.Y - origin.Y));

                drawing.DrawLine(
                    pen,
                    (float)(_point4.X - origin.X),
                    (float)(_point4.Y - origin.Y),
                    (float)(_point1.X - origin.X),
                    (float)(_point1.Y - origin.Y));
            }
        }

        private static ScenePoint RotatePoint(ScenePoint point, ScenePoint center, double cos, double sin)
        {
            double offsetX = point.X - center.X;
            double offsetY = point.Y - center.Y;

            return new ScenePoint(
                center.X + ((offsetX * cos) - (offsetY * sin)),
                center.Y + ((offsetX * sin) + (offsetY * cos)));
        }

        private static double ReflectCoordinate(double coordinate, double axis)
        {
            return axis + (axis - coordinate);
        }

        private ScenePoint CalculateCenter()
        {
            return new ScenePoint(
                (_point1.X / 2.0) + (_point3.X / 2.0),
                (_point1.Y / 2.0) + (_point3.Y / 2.0));
        }
    }
}
