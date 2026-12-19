// Исходный файл проекта Scene2d.

namespace Scene2d
{
    /// <summary>
    /// Прямоугольник со сторонами вдоль осей координат, заданный двумя противоположными вершинами.
    /// </summary>
    public struct SceneRectangle
    {
        /// <summary>
        /// Получает или задает верхнюю левую вершину.
        /// </summary>
        public ScenePoint Vertex1 { get; set; }

        /// <summary>
        /// Получает или задает нижнюю правую вершину.
        /// </summary>
        public ScenePoint Vertex2 { get; set; }
    }
}
