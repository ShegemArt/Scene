// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Объединяет именованные фигуры и группы.
    /// </summary>
    public class GroupCommand : ICommand
    {
        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="GroupCommand"/>.
        /// </summary>
        /// <param name="name">Имя новой группы.</param>
        /// <param name="childFigures">Имена участников группы.</param>
        public GroupCommand(string name, IEnumerable<string> childFigures)
        {
            Name = name;
            ChildFigures = childFigures.ToArray();
        }

        /// <summary>
        /// Получает имя новой группы.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Получает имена участников группы.
        /// </summary>
        public IReadOnlyList<string> ChildFigures { get; }

        /// <inheritdoc/>
        public string FriendlyResultMessage => $"Created group {Name}";

        /// <inheritdoc/>
        public void Apply(Scene scene)
        {
            scene.CreateCompositeFigure(Name, ChildFigures);
        }
    }
}
