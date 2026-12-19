// Исходный файл проекта Scene2d.

namespace Scene2d.Figures
{
    using System;
    using System.Drawing;

    /// <summary>
    /// Геометрическая фигура, которую можно преобразовывать и рисовать.
    /// </summary>
    public interface IFigure : ICloneable
    {
        /// <summary>
        /// Вычисляет границы фигуры вдоль осей координат.
        /// </summary>
        /// <returns>Описывающий прямоугольник.</returns>
        SceneRectangle CalculateCircumscribingRectangle();

        /// <summary>
        /// Переносит фигуру на заданный вектор.
        /// </summary>
        /// <param name="vector">Вектор переноса.</param>
        void Move(ScenePoint vector);

        /// <summary>
        /// Поворачивает фигуру.
        /// </summary>
        /// <param name="angle">Угол поворота в градусах.</param>
        void Rotate(double angle);

        /// <summary>
        /// Отражает фигуру относительно выбранной оси.
        /// </summary>
        /// <param name="orientation">Направление оси отражения.</param>
        void Reflect(ReflectOrientation orientation);

        /// <summary>
        /// Рисует фигуру на изображении сцены.
        /// </summary>
        /// <param name="origin">Координаты верхнего левого угла изображения в сцене.</param>
        /// <param name="drawing">Поверхность для рисования.</param>
        void Draw(ScenePoint origin, Graphics drawing);
    }
}
