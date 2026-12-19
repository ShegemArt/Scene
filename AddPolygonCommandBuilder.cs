// Исходный файл проекта Scene2d.

namespace Scene2d.CommandBuilders
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using Scene2d.Commands;
    using Scene2d.Exceptions;
    using Scene2d.Figures;

    /// <summary>
    /// Собирает многострочную команду добавления многоугольника.
    /// </summary>
    public class AddPolygonCommandBuilder : ICommandBuilder
    {
        private static readonly Regex HeaderPattern = new Regex($@"\A\s*add\s+polygon\s+(?<name>{CommandSyntax.Name})\s*\z");
        private static readonly Regex PointPattern = new Regex($@"\A[ \t]+add\s+point\s+{CommandSyntax.Point}\s*\z");
        private static readonly Regex EndPattern = new Regex(@"\A\s*end\s+polygon\s*\z");

        private readonly List<ScenePoint> _points = new List<ScenePoint>();
        private string _name;

        /// <inheritdoc/>
        public bool IsCommandReady => ParsedCommand != null;

        private ICommand ParsedCommand { get; set; }

        /// <inheritdoc/>
        public void AppendLine(string line)
        {
            if (_name == null)
            {
                ParsedCommand = null;
                _name = CommandSyntax.Match(HeaderPattern, line).Groups["name"].Value;
                return;
            }

            if (IsEndLine(line))
            {
                FinishPolygon();
                return;
            }

            AddPoint(CommandSyntax.ReadPoint(CommandSyntax.Match(PointPattern, line)));
        }

        /// <inheritdoc/>
        public ICommand GetCommand()
        {
            return ParsedCommand ?? throw new InvalidOperationException("Команда ещё не разобрана.");
        }

        /// <summary>
        /// Проверяет, завершает ли строка блок многоугольника.
        /// </summary>
        /// <param name="line">Строка после удаления комментария.</param>
        /// <returns>Признак команды end polygon.</returns>
        internal static bool IsEndLine(string line)
        {
            return EndPattern.IsMatch(line);
        }

        private static bool SegmentsIntersect(ScenePoint a, ScenePoint b, ScenePoint c, ScenePoint d)
        {
            double abC = CrossProduct(a, b, c);
            double abD = CrossProduct(a, b, d);
            double cdA = CrossProduct(c, d, a);
            double cdB = CrossProduct(c, d, b);

            return (HaveOppositeSigns(abC, abD) && HaveOppositeSigns(cdA, cdB))
                || (abC == 0 && IsWithinSegmentBounds(a, b, c))
                || (abD == 0 && IsWithinSegmentBounds(a, b, d))
                || (cdA == 0 && IsWithinSegmentBounds(c, d, a))
                || (cdB == 0 && IsWithinSegmentBounds(c, d, b));
        }

        private static bool AdjacentSidesOverlap(ScenePoint first, ScenePoint common, ScenePoint last)
        {
            return CrossProduct(first, common, last) == 0
                && (IsWithinSegmentBounds(first, common, last) || IsWithinSegmentBounds(common, last, first));
        }

        private static bool IsWithinSegmentBounds(ScenePoint start, ScenePoint end, ScenePoint point)
        {
            return point.X >= Math.Min(start.X, end.X)
                && point.X <= Math.Max(start.X, end.X)
                && point.Y >= Math.Min(start.Y, end.Y)
                && point.Y <= Math.Max(start.Y, end.Y);
        }

        private static double CrossProduct(ScenePoint origin, ScenePoint first, ScenePoint second)
        {
            return ((first.X - origin.X) * (second.Y - origin.Y))
                - ((first.Y - origin.Y) * (second.X - origin.X));
        }

        private static bool HaveOppositeSigns(double first, double second)
        {
            return (first < 0 && second > 0) || (first > 0 && second < 0);
        }

        private void AddPoint(ScenePoint point)
        {
            if (_points.Contains(point))
            {
                throw new BadPolygonPointException();
            }

            int count = _points.Count;
            if (count >= 2 && AdjacentSidesOverlap(_points[count - 2], _points[count - 1], point))
            {
                throw new BadPolygonPointException();
            }

            // Соседняя сторона уже проверена отдельно, так как общая вершина допустима.
            for (int i = 0; i < count - 2; i++)
            {
                if (SegmentsIntersect(_points[i], _points[i + 1], _points[count - 1], point))
                {
                    throw new BadPolygonPointException();
                }
            }

            _points.Add(point);
        }

        private void FinishPolygon()
        {
            int count = _points.Count;
            if (count < 3)
            {
                throw new BadPolygonPointNumberException();
            }

            ScenePoint first = _points[0];
            ScenePoint last = _points[count - 1];
            if (AdjacentSidesOverlap(_points[count - 2], last, first)
                || AdjacentSidesOverlap(last, first, _points[1]))
            {
                throw new BadPolygonPointException();
            }

            // У замыкающей стороны общие вершины с первой и последней сторонами.
            for (int i = 1; i < count - 2; i++)
            {
                if (SegmentsIntersect(_points[i], _points[i + 1], last, first))
                {
                    throw new BadPolygonPointException();
                }
            }

            ParsedCommand = new AddFigureCommand(_name, new PolygonFigure(_points.ToArray()));
            _points.Clear();
            _name = null;
        }
    }
}
