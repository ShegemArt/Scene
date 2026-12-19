// Исходный файл проекта Scene2d.

namespace Scene2d.Figures
{
    using System;
    using System.Drawing;
    using System.Linq;

    /// <summary>
    /// Многоугольник, заданный вершинами в порядке обхода.
    /// </summary>
    public class PolygonFigure : IFigure
    {
        private readonly ScenePoint[] _points;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="PolygonFigure"/>.
        /// </summary>
        /// <param name="points">Вершины многоугольника в порядке обхода.</param>
        /// <exception cref="ArgumentNullException">Массив вершин не передан.</exception>
        /// <exception cref="ArgumentException">В массиве меньше трёх вершин.</exception>
        public PolygonFigure(ScenePoint[] points)
        {
            ArgumentNullException.ThrowIfNull(points);

            if (points.Length < 3)
            {
                throw new ArgumentException("Для многоугольника нужны хотя бы три вершины.", nameof(points));
            }

            _points = (ScenePoint[])points.Clone();
        }

        /// <summary>
        /// Находит минимальный прямоугольник вдоль осей координат, охватывающий все вершины.
        /// </summary>
        /// <returns>Верхний левый и нижний правый углы описывающего прямоугольника.</returns>
        public SceneRectangle CalculateCircumscribingRectangle()
        {
            ScenePoint firstPoint = _points[0];
            double minX = firstPoint.X;
            double minY = firstPoint.Y;
            double maxX = firstPoint.X;
            double maxY = firstPoint.Y;

            for (int i = 1; i < _points.Length; i++)
            {
                ScenePoint point = _points[i];
                minX = Math.Min(minX, point.X);
                minY = Math.Min(minY, point.Y);
                maxX = Math.Max(maxX, point.X);
                maxY = Math.Max(maxY, point.Y);
            }

            return new SceneRectangle
            {
                Vertex1 = new ScenePoint(minX, minY),
                Vertex2 = new ScenePoint(maxX, maxY),
            };
        }

        /// <summary>
        /// Создаёт многоугольник с собственным массивом вершин.
        /// </summary>
        /// <returns>Независимая копия многоугольника.</returns>
        public object Clone()
        {
            return new PolygonFigure(_points);
        }

        /// <summary>
        /// Рисует контур многоугольника, соединяя последнюю вершину с первой.
        /// </summary>
        /// <param name="origin">Координаты верхнего левого угла изображения в сцене.</param>
        /// <param name="drawing">Поверхность для рисования.</param>
        public void Draw(ScenePoint origin, Graphics drawing)
        {
            using (var pen = new Pen(Color.DarkOrchid))
            {
                for (var i = 0; i < _points.Length; i++)
                {
                    ScenePoint firstPoint = _points[i];
                    ScenePoint secondPoint = i >= _points.Length - 1 ? _points.First() : _points[i + 1];

                    drawing.DrawLine(
                        pen,
                        (float)(firstPoint.X - origin.X),
                        (float)(firstPoint.Y - origin.Y),
                        (float)(secondPoint.X - origin.X),
                        (float)(secondPoint.Y - origin.Y));
                }
            }
        }

        /// <summary>
        /// Переносит все вершины многоугольника на заданный вектор.
        /// </summary>
        /// <param name="vector">Вектор переноса.</param>
        public void Move(ScenePoint vector)
        {
            for (int i = 0; i < _points.Length; i++)
            {
                _points[i] += vector;
            }
        }

        /// <summary>
        /// Отражает многоугольник относительно выбранной оси через его центр.
        /// </summary>
        /// <param name="orientation">Направление оси отражения.</param>
        /// <exception cref="ArgumentOutOfRangeException">Передано неизвестное направление оси.</exception>
        public void Reflect(ReflectOrientation orientation)
        {
            ScenePoint center = CalculateCenter();

            switch (orientation)
            {
                case ReflectOrientation.Horizontal:
                    for (int i = 0; i < _points.Length; i++)
                    {
                        _points[i].Y = center.Y + (center.Y - _points[i].Y);
                    }

                    break;

                case ReflectOrientation.Vertical:
                    for (int i = 0; i < _points.Length; i++)
                    {
                        _points[i].X = center.X + (center.X - _points[i].X);
                    }

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(orientation));
            }
        }

        /// <summary>
        /// Поворачивает все вершины многоугольника вокруг его центра.
        /// </summary>
        /// <param name="angle">Угол в градусах. Положительный угол задаёт поворот по часовой стрелке на изображении.</param>
        public void Rotate(double angle)
        {
            ScenePoint center = CalculateCenter();
            double radians = (angle % 360.0) * (Math.PI / 180.0);
            double cos = Math.Cos(radians);
            double sin = Math.Sin(radians);

            for (int i = 0; i < _points.Length; i++)
            {
                double offsetX = _points[i].X - center.X;
                double offsetY = _points[i].Y - center.Y;

                _points[i] = new ScenePoint(
                    center.X + ((offsetX * cos) - (offsetY * sin)),
                    center.Y + ((offsetX * sin) + (offsetY * cos)));
            }
        }

        private ScenePoint CalculateCenter()
        {
            ScenePoint origin = _points[0];
            ScenePoint previous = _points[1];
            double doubleArea = 0;
            double weightedX = 0;
            double weightedY = 0;

            for (int i = 2; i < _points.Length; i++)
            {
                ScenePoint current = _points[i];
                double previousX = previous.X - origin.X;
                double previousY = previous.Y - origin.Y;
                double currentX = current.X - origin.X;
                double currentY = current.Y - origin.Y;
                double doubleTriangleArea = (previousX * currentY) - (previousY * currentX);

                doubleArea += doubleTriangleArea;
                weightedX += (previousX + currentX) * doubleTriangleArea;
                weightedY += (previousY + currentY) * doubleTriangleArea;
                previous = current;
            }

            if (doubleArea == 0)
            {
                return new ScenePoint(_points.Average(point => point.X), _points.Average(point => point.Y));
            }

            return new ScenePoint(
                origin.X + ((weightedX / doubleArea) / 3.0),
                origin.Y + ((weightedY / doubleArea) / 3.0));
        }
    }
}
