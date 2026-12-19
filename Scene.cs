// Исходный файл проекта Scene2d.

namespace Scene2d
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Scene2d.Exceptions;
    using Scene2d.Figures;

    /// <summary>
    /// Хранит именованные фигуры и группы.
    /// </summary>
    public class Scene
    {
        private readonly Dictionary<string, IFigure> _figures;
        private readonly Dictionary<string, ICompositeFigure> _compositeFigures;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Scene"/> с пустыми словарями фигур и групп.
        /// </summary>
        public Scene()
        {
            _figures = new Dictionary<string, IFigure>(StringComparer.Ordinal);
            _compositeFigures = new Dictionary<string, ICompositeFigure>(StringComparer.Ordinal);
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Scene"/> на основе двух словарей.
        /// </summary>
        /// <param name="figures">Имена и обычные фигуры.</param>
        /// <param name="compositeFigures">Имена и группы фигур.</param>
        /// <exception cref="ArgumentNullException">Передан <see langword="null"/> вместо словаря, имени или объекта.</exception>
        /// <exception cref="NameAlreadyExistsException">Имя объекта повторяется.</exception>
        /// <remarks>Сцена копирует записи словарей и хранит переданные экземпляры фигур и групп.</remarks>
        public Scene(IDictionary<string, IFigure> figures, IDictionary<string, ICompositeFigure> compositeFigures)
            : this()
        {
            ArgumentNullException.ThrowIfNull(figures);
            ArgumentNullException.ThrowIfNull(compositeFigures);

            foreach (var entry in figures)
            {
                AddFigure(entry.Key, entry.Value);
            }

            foreach (var entry in compositeFigures)
            {
                AddFigure(entry.Key, entry.Value);
            }
        }

        /// <summary>
        /// Добавляет фигуру в сцену под указанным именем.
        /// </summary>
        /// <param name="name">Имя фигуры.</param>
        /// <param name="figure">Фигура для добавления.</param>
        /// <exception cref="ArgumentNullException">Имя или фигура равны <see langword="null"/>.</exception>
        /// <exception cref="NameAlreadyExistsException">Имя уже занято фигурой, группой или всей сценой.</exception>
        public void AddFigure(string name, IFigure figure)
        {
            ArgumentNullException.ThrowIfNull(figure);
            EnsureNameAvailable(name);
            RegisterFigure(name, figure);
        }

        /// <summary>
        /// Вычисляет общие границы всех фигур сцены.
        /// </summary>
        /// <returns>Описывающий прямоугольник сцены.</returns>
        /// <exception cref="CommandException">Сцена не содержит фигур для расчёта границ.</exception>
        public SceneRectangle CalculateSceneCircumscribingRectangle()
        {
            return CalculateBounds(ListDrawableFigures()) ?? throw new CommandException("Сцена пустая!");
        }

        /// <summary>
        /// Объединяет именованные фигуры и группы под одним именем верхнего уровня.
        /// </summary>
        /// <param name="name">Имя новой группы.</param>
        /// <param name="childFigures">Имена фигур или групп, входящих в новую группу.</param>
        /// <exception cref="ArgumentNullException">Имя группы, список имён или имя участника равны <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Список участников пуст.</exception>
        /// <exception cref="NameAlreadyExistsException">Имя группы уже занято или зарезервировано.</exception>
        /// <exception cref="BadNameException">Один из участников отсутствует.</exception>
        /// <remarks>Каждое имя участника учитывается один раз. После группировки участники доступны через новую группу.</remarks>
        public void CreateCompositeFigure(string name, IEnumerable<string> childFigures)
        {
            ArgumentNullException.ThrowIfNull(childFigures);
            EnsureNameAvailable(name);

            var childNames = new HashSet<string>();
            var children = new List<IFigure>();
            foreach (string childName in childFigures)
            {
                if (childNames.Add(childName))
                {
                    children.Add(GetFigure(childName));
                }
            }

            if (children.Count == 0)
            {
                throw new ArgumentException("Полученный список пустой!");
            }

            var group = new CompositeFigure(children);
            _compositeFigures.Add(name, group);
            foreach (string childName in childNames)
            {
                Delete(childName);
            }
        }

        /// <summary>
        /// Вычисляет границы именованной фигуры или группы.
        /// </summary>
        /// <param name="name">Имя фигуры или группы.</param>
        /// <returns>Описывающий прямоугольник выбранного объекта.</returns>
        /// <exception cref="ArgumentNullException">Имя равно <see langword="null"/>.</exception>
        /// <exception cref="BadNameException">Фигура или группа с указанным именем отсутствует.</exception>
        /// <exception cref="CommandException">Указанная группа не содержит фигур.</exception>
        public SceneRectangle CalculateCircumscribingRectangle(string name)
        {
            IFigure figure = GetFigure(name);
            if (figure is ICompositeFigure group)
            {
                var ordinaryFigures = CollectOrdinaryFigures(group.ChildFigures);
                return CalculateBounds(ordinaryFigures)
                    ?? throw new CommandException("Невозможно вычислить границы пустой группы.");
            }

            return figure.CalculateCircumscribingRectangle();
        }

        /// <summary>
        /// Переносит все фигуры сцены.
        /// </summary>
        /// <param name="vector">Вектор переноса.</param>
        public void MoveScene(ScenePoint vector)
        {
            foreach (IFigure figure in GetSceneObjects())
            {
                figure.Move(vector);
            }
        }

        /// <summary>
        /// Переносит именованную фигуру или группу.
        /// </summary>
        /// <param name="name">Имя фигуры или группы.</param>
        /// <param name="vector">Вектор переноса.</param>
        /// <exception cref="ArgumentNullException">Имя равно <see langword="null"/>.</exception>
        /// <exception cref="BadNameException">Фигура или группа с указанным именем отсутствует.</exception>
        public void Move(string name, ScenePoint vector)
        {
            GetFigure(name).Move(vector);
        }

        /// <summary>
        /// Поворачивает каждую фигуру сцены вокруг её центра.
        /// </summary>
        /// <param name="angle">Угол поворота в градусах.</param>
        public void RotateScene(double angle)
        {
            foreach (IFigure figure in GetSceneObjects())
            {
                figure.Rotate(angle);
            }
        }

        /// <summary>
        /// Поворачивает именованную фигуру или фигуры группы.
        /// </summary>
        /// <param name="name">Имя фигуры или группы.</param>
        /// <param name="angle">Угол поворота в градусах.</param>
        /// <exception cref="ArgumentNullException">Имя равно <see langword="null"/>.</exception>
        /// <exception cref="BadNameException">Фигура или группа с указанным именем отсутствует.</exception>
        public void Rotate(string name, double angle)
        {
            GetFigure(name).Rotate(angle);
        }

        /// <summary>
        /// Перечисляет обычные фигуры сцены, включая участников вложенных групп.
        /// </summary>
        /// <returns>Список фигур в порядке отрисовки, без повторов.</returns>
        public IEnumerable<IFigure> ListDrawableFigures()
        {
            var drawableFigures = new List<IFigure>();

            foreach (IFigure figure in _figures.Values)
            {
                if (!drawableFigures.Contains(figure))
                {
                    drawableFigures.Add(figure);
                }
            }

            IFigure[] groupFigures = CollectOrdinaryFigures(_compositeFigures.Values);
            foreach (IFigure figure in groupFigures)
            {
                if (!drawableFigures.Contains(figure))
                {
                    drawableFigures.Add(figure);
                }
            }

            return drawableFigures;
        }

        /// <summary>
        /// Копирует фигуры сцены в отдельную группу.
        /// </summary>
        /// <param name="copyName">Имя новой группы.</param>
        /// <exception cref="ArgumentNullException">Имя копии равно <see langword="null"/>.</exception>
        /// <exception cref="NameAlreadyExistsException">Имя копии уже занято или зарезервировано.</exception>
        /// <remarks>Копирование пустой сцены создаёт пустую группу.</remarks>
        public void CopyScene(string copyName)
        {
            EnsureNameAvailable(copyName);
            var copy = new CompositeFigure(GetSceneObjects().ToList());
            _compositeFigures.Add(copyName, copy);
        }

        /// <summary>
        /// Копирует именованную фигуру или группу.
        /// </summary>
        /// <param name="originalName">Имя исходного объекта.</param>
        /// <param name="copyName">Имя нового объекта.</param>
        /// <exception cref="ArgumentNullException">Одно из имён равно <see langword="null"/>.</exception>
        /// <exception cref="BadNameException">Исходный объект отсутствует.</exception>
        /// <exception cref="NameAlreadyExistsException">Имя копии уже занято или зарезервировано.</exception>
        public void Copy(string originalName, string copyName)
        {
            IFigure original = GetFigure(originalName);
            EnsureNameAvailable(copyName);
            RegisterFigure(copyName, (IFigure)original.Clone());
        }

        /// <summary>
        /// Удаляет из сцены все фигуры и группы.
        /// </summary>
        public void DeleteScene()
        {
            _figures.Clear();
            _compositeFigures.Clear();
        }

        /// <summary>
        /// Удаляет именованную фигуру или группу.
        /// </summary>
        /// <param name="name">Имя фигуры или группы.</param>
        /// <exception cref="ArgumentNullException">Имя равно <see langword="null"/>.</exception>
        /// <exception cref="BadNameException">Фигура или группа с указанным именем отсутствует.</exception>
        public void Delete(string name)
        {
            if (!_figures.Remove(name) && !_compositeFigures.Remove(name))
            {
                throw new BadNameException();
            }
        }

        /// <summary>
        /// Отражает каждую фигуру сцены относительно оси, проходящей через её центр.
        /// </summary>
        /// <param name="reflectOrientation">Направление оси отражения.</param>
        /// <exception cref="ArgumentOutOfRangeException">Одна из фигур не поддерживает указанное направление.</exception>
        public void ReflectScene(ReflectOrientation reflectOrientation)
        {
            foreach (IFigure figure in GetSceneObjects())
            {
                figure.Reflect(reflectOrientation);
            }
        }

        /// <summary>
        /// Отражает именованную фигуру или фигуры группы.
        /// </summary>
        /// <param name="name">Имя фигуры или группы.</param>
        /// <param name="reflectOrientation">Направление оси отражения.</param>
        /// <exception cref="ArgumentNullException">Имя равно <see langword="null"/>.</exception>
        /// <exception cref="BadNameException">Фигура или группа с указанным именем отсутствует.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Фигура или один из участников группы не поддерживает указанное направление.</exception>
        public void Reflect(string name, ReflectOrientation reflectOrientation)
        {
            GetFigure(name).Reflect(reflectOrientation);
        }

        private static SceneRectangle? CalculateBounds(IEnumerable<IFigure> figures)
        {
            var vertices = figures
                .Select(figure => figure.CalculateCircumscribingRectangle())
                .SelectMany(bounds => new[] { bounds.Vertex1, bounds.Vertex2 })
                .ToList();

            if (vertices.Count == 0)
            {
                return null;
            }

            return new SceneRectangle
            {
                Vertex1 = new ScenePoint(vertices.Min(point => point.X), vertices.Min(point => point.Y)),
                Vertex2 = new ScenePoint(vertices.Max(point => point.X), vertices.Max(point => point.Y)),
            };
        }

        /// <summary>
        /// Собирает обычные фигуры, раскрывая вложенные группы в порядке их участников.
        /// </summary>
        /// <param name="figures">Фигуры и группы на текущем уровне.</param>
        /// <returns>Массив обычных фигур.</returns>
        private static IFigure[] CollectOrdinaryFigures(IEnumerable<IFigure> figures)
        {
            var ordinaryFigures = new List<IFigure>();
            foreach (IFigure figure in figures)
            {
                if (figure is ICompositeFigure group)
                {
                    ordinaryFigures.AddRange(CollectOrdinaryFigures(group.ChildFigures));
                }
                else
                {
                    ordinaryFigures.Add(figure);
                }
            }

            return ordinaryFigures.ToArray();
        }

        /// <summary>
        /// Перечисляет объекты из обоих словарей сцены.
        /// </summary>
        /// <returns>Обычные фигуры и группы верхнего уровня.</returns>
        private IEnumerable<IFigure> GetSceneObjects()
        {
            return _figures.Values.Concat(_compositeFigures.Values).Distinct();
        }

        /// <summary>
        /// Ищет один именованный объект в обоих словарях сцены.
        /// </summary>
        /// <param name="name">Имя фигуры или группы.</param>
        /// <returns>Найденная фигура или группа.</returns>
        /// <exception cref="ArgumentNullException">Имя равно <see langword="null"/>.</exception>
        /// <exception cref="BadNameException">Объект с указанным именем отсутствует.</exception>
        private IFigure GetFigure(string name)
        {
            if (_figures.TryGetValue(name, out IFigure figure))
            {
                return figure;
            }

            if (_compositeFigures.TryGetValue(name, out ICompositeFigure group))
            {
                return group;
            }

            throw new BadNameException();
        }

        /// <summary>
        /// Проверяет доступность имени в обоих словарях сцены.
        /// </summary>
        /// <param name="name">Имя нового объекта.</param>
        /// <exception cref="ArgumentNullException">Имя равно <see langword="null"/>.</exception>
        /// <exception cref="NameAlreadyExistsException">Имя уже занято или зарезервировано для всей сцены.</exception>
        private void EnsureNameAvailable(string name)
        {
            if (name == "scene" || _figures.ContainsKey(name) || _compositeFigures.ContainsKey(name))
            {
                throw new NameAlreadyExistsException();
            }
        }

        private void RegisterFigure(string name, IFigure figure)
        {
            if (figure is ICompositeFigure group)
            {
                _compositeFigures.Add(name, group);
            }
            else
            {
                _figures.Add(name, figure);
            }
        }
    }
}
