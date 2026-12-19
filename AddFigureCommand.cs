// Исходный файл проекта Scene2d.

namespace Scene2d.Commands
{
    using Scene2d.Figures;

    /// <summary>
    /// Добавляет именованную фигуру в сцену.
    /// </summary>
    public class AddFigureCommand : ICommand
    {
        private readonly string _name;

        private readonly IFigure _figure;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="AddFigureCommand"/>.
        /// </summary>
        /// <param name="name">Имя фигуры в сцене.</param>
        /// <param name="figure">Фигура для добавления.</param>
        public AddFigureCommand(string name, IFigure figure)
        {
            _name = name;
            _figure = figure;
        }

        /// <inheritdoc/>
        public string FriendlyResultMessage
        {
            get { return "Added figure " + _name + " of type " + _figure.GetType().Name; }
        }

        /// <inheritdoc/>
        public void Apply(Scene scene)
        {
            scene.AddFigure(_name, _figure);
        }
    }
}
