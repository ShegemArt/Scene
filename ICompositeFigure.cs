// Исходный файл проекта Scene2d.

namespace Scene2d.Figures
{
    using System.Collections.Generic;

    /// <summary>
    /// Фигура, объединяющая несколько дочерних фигур.
    /// </summary>
    public interface ICompositeFigure : IFigure
    {
        /// <summary>
        /// Получает список дочерних фигур.
        /// </summary>
        IList<IFigure> ChildFigures { get; }
    }
}
