// Исходный файл проекта Scene2d.

namespace Scene2d
{
    /// <summary>
    /// Точка или вектор на плоскости.
    /// </summary>
    public struct ScenePoint
    {
        /// <summary>
        /// Инициализирует новый экземпляр структуры <see cref="ScenePoint"/>.
        /// </summary>
        /// <param name="x">Горизонтальная координата.</param>
        /// <param name="y">Вертикальная координата.</param>
        public ScenePoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Получает или задает горизонтальную координату.
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Получает или задает вертикальную координату.
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Складывает соответствующие координаты двух точек или векторов.
        /// </summary>
        /// <param name="p1">Первое слагаемое.</param>
        /// <param name="p2">Второе слагаемое.</param>
        public static ScenePoint operator +(ScenePoint p1, ScenePoint p2)
        {
            return new ScenePoint(p1.X + p2.X, p1.Y + p2.Y);
        }
    }
}
