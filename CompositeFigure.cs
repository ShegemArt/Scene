// Исходный файл проекта Scene2d.

namespace Scene2d.Figures
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;

    /// <summary>
    /// Группа фигур, к которым можно применять общие операции.
    /// </summary>
    public class CompositeFigure : ICompositeFigure
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="CompositeFigure"/>.
        /// </summary>
        /// <param name="figures">Фигуры, из которых создаются независимые копии для группы.</param>
        /// <exception cref="ArgumentNullException">Список фигур не передан.</exception>
        /// <exception cref="ArgumentException">Список содержит пустую ссылку на фигуру.</exception>
        public CompositeFigure(IList<IFigure> figures)
        {
            ArgumentNullException.ThrowIfNull(figures);

            ChildFigures = new List<IFigure>(figures.Count);
            foreach (IFigure figure in figures)
            {
                if (figure == null)
                {
                    throw new ArgumentException("Список должен содержать только фигуры.", nameof(figures));
                }

                ChildFigures.Add((IFigure)figure.Clone());
            }
        }

        /// <inheritdoc/>
        public IList<IFigure> ChildFigures { get; }

        /// <summary>
        /// Вычисляет общие границы дочерних фигур и вложенных групп.
        /// </summary>
        /// <returns>Верхний левый и нижний правый углы описывающего прямоугольника.</returns>
        /// <exception cref="InvalidOperationException">Группа или одна из вложенных групп пуста.</exception>
        public SceneRectangle CalculateCircumscribingRectangle()
        {
            if (ChildFigures.Count == 0)
            {
                throw new InvalidOperationException("Невозможно вычислить границы пустой группы.");
            }

            double minX = double.PositiveInfinity;
            double minY = double.PositiveInfinity;
            double maxX = double.NegativeInfinity;
            double maxY = double.NegativeInfinity;

            foreach (IFigure figure in ChildFigures)
            {
                SceneRectangle box = figure.CalculateCircumscribingRectangle();
                minX = Math.Min(minX, Math.Min(box.Vertex1.X, box.Vertex2.X));
                minY = Math.Min(minY, Math.Min(box.Vertex1.Y, box.Vertex2.Y));
                maxX = Math.Max(maxX, Math.Max(box.Vertex1.X, box.Vertex2.X));
                maxY = Math.Max(maxY, Math.Max(box.Vertex1.Y, box.Vertex2.Y));
            }

            return new SceneRectangle
            {
                Vertex1 = new ScenePoint(minX, minY),
                Vertex2 = new ScenePoint(maxX, maxY),
            };
        }

        /// <summary>
        /// Создаёт независимую копию группы и её вложенных фигур.
        /// </summary>
        /// <returns>Глубокая копия группы.</returns>
        public object Clone()
        {
            return new CompositeFigure(ChildFigures);
        }

        /// <summary>
        /// Рисует все дочерние фигуры относительно одного начала изображения.
        /// </summary>
        /// <param name="origin">Координаты верхнего левого угла изображения в сцене.</param>
        /// <param name="drawing">Поверхность для рисования.</param>
        public void Draw(ScenePoint origin, Graphics drawing)
        {
            foreach (var figure in ChildFigures)
            {
                figure.Draw(origin, drawing);
            }
        }

        /// <summary>
        /// Переносит все дочерние фигуры на один вектор.
        /// </summary>
        /// <param name="vector">Вектор переноса.</param>
        public void Move(ScenePoint vector)
        {
            foreach (var figure in ChildFigures)
            {
                figure.Move(vector);
            }
        }

        /// <summary>
        /// Отражает каждую фигуру относительно оси, проходящей через её собственный центр.
        /// </summary>
        /// <param name="orientation">Направление оси отражения.</param>
        public void Reflect(ReflectOrientation orientation)
        {
            foreach (var figure in ChildFigures)
            {
                figure.Reflect(orientation);
            }
        }

        /// <summary>
        /// Поворачивает каждую фигуру вокруг её собственного центра.
        /// </summary>
        /// <param name="angle">Угол поворота в градусах.</param>
        public void Rotate(double angle)
        {
            foreach (var figure in ChildFigures)
            {
                figure.Rotate(angle);
            }
        }
    }
}
