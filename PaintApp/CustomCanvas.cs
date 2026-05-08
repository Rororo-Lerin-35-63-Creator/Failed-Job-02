// CustomCanvas.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PaintApp // <-- Убедитесь, что это пространство имен соответствует вашему проекту
{
    /// <summary>
    /// Пользовательский элемент управления Canvas, который обрабатывает рисование и стирание.
    /// </summary>
    public class CustomCanvas : Canvas
    {
        private Point _lastPoint; // Последняя точка для рисования/стирания
        private bool _isDrawing = false; // Флаг, указывающий, находится ли мышь в режиме рисования
        private bool _isErasing = false;  // Флаг, указывающий, находится ли мышь в режиме стирания

        private double _brushSize = 5.0;  // Текущий размер кисти/ластика
        private Color _brushColor = Colors.Black; // Текущий цвет кисти

        /// <summary>
        /// Получает или устанавливает размер кисти/ластика.
        /// </summary>
        public double BrushSize
        {
            get { return _brushSize; }
            set { _brushSize = value; }
        }

        /// <summary>
        /// Получает или устанавливает цвет кисти.
        /// </summary>
        public Color BrushColor
        {
            get { return _brushColor; }
            set { _brushColor = value; }
        }

        /// <summary>
        /// Устанавливает режим работы холста: рисование или стирание.
        /// </summary>
        /// <param name="isErasingMode">True для режима стирания, False для режима рисования.</param>
        public void SetMode(bool isErasingMode)
        {
            _isErasing = isErasingMode;
            // При переключении режима, сбрасываем флаг рисования.
            if (_isErasing)
            {
                _isDrawing = false;
            }
        }

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);

            // Обрабатываем только нажатие левой кнопки мыши
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                _lastPoint = e.GetPosition(this);

                if (_isErasing)
                {
                    // В режиме стирания, сразу стираем под курсором при нажатии
                    EraseAtPoint(_lastPoint);
                }
                else
                {
                    // В режиме рисования, начинаем рисование
                    _isDrawing = true;
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // Обрабатываем только движение при зажатой левой кнопке мыши
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Point currentPoint = e.GetPosition(this);

                if (_isDrawing)
                {
                    // Если в режиме рисования, рисуем линию от последней точки до текущей
                    DrawLine(_lastPoint, currentPoint);
                    _lastPoint = currentPoint; // Обновляем последнюю точку
                }
                else if (_isErasing)
                {
                    // Если в режиме стирания, стираем под курсором
                    EraseAtPoint(currentPoint);
                    _lastPoint = currentPoint; // Обновляем последнюю точку для непрерывного стирания
                }
            }
        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);

            // Обрабатываем отпускание левой кнопки мыши
            if (e.LeftButton == MouseButtonState.Released)
            {
                _isDrawing = false; // Прекращаем рисование

                // Если были в режиме стирания, делаем однократное стирание в конечной точке,
                // чтобы гарантировать стирание, даже если движение было очень коротким.
                if (_isErasing)
                {
                    EraseAtPoint(e.GetPosition(this));
                }
            }
        }

        /// <summary>
        /// Рисует линию на холсте.
        /// </summary>
        private void DrawLine(Point startPoint, Point endPoint)
        {
            Line line = new Line
            {
                Stroke = new SolidColorBrush(BrushColor), // Используем текущий цвет кисти
                StrokeThickness = BrushSize,             // Используем текущий размер кисти
                X1 = startPoint.X,
                Y1 = startPoint.Y,
                X2 = endPoint.X,
                Y2 = endPoint.Y,
                StrokeStartLineCap = PenLineCap.Round,   // Скругляем начало линии
                StrokeEndLineCap = PenLineCap.Round      // Скругляем конец линии
            };
            this.Children.Add(line); // Добавляем линию на холст
        }

        /// <summary>
        /// Стирает элементы (линии) под заданной точкой.
        /// </summary>
        private void EraseAtPoint(Point point)
        {
            // Создаем список для элементов, которые нужно удалить.
            // Модифицировать коллекцию Children во время её перебора нельзя.
            var elementsToRemove = new List<UIElement>();

            // Перебираем все дочерние элементы холста
            foreach (UIElement child in this.Children)
            {
                // Проверяем, является ли дочерний элемент линией
                if (child is Line line)
                {
                    // Если точка находится достаточно близко к линии, добавляем ее в список для удаления
                    if (IsPointNearLine(point, line))
                    {
                        elementsToRemove.Add(child);
                    }
                }
                // Здесь можно добавить обработку других типов фигур, если они будут использоваться.
            }

            // Удаляем все элементы, которые были помечены для удаления
            foreach (var element in elementsToRemove)
            {
                this.Children.Remove(element);
            }
        }

        /// <summary>
        /// Проверяет, находится ли заданная точка достаточно близко к линии, учитывая ее толщину.
        /// </summary>
        private bool IsPointNearLine(Point p, Line line)
        {
            // Вычисляем расстояние от точки до отрезка линии
            double distance = CalculateDistanceToLine(p, new Point(line.X1, line.Y1), new Point(line.X2, line.Y2));

            // Если расстояние меньше или равно половине толщины линии (с небольшим допуском), считаем, что точка "на" линии.
            // Добавляем небольшой допуск (1.0), чтобы стирание было более отзывчивым.
            return distance <= (line.StrokeThickness / 2.0) + 1.0;
        }

        /// <summary>
        /// Вычисляет кратчайшее расстояние от точки до отрезка.
        /// </summary>
        private double CalculateDistanceToLine(Point p, Point a, Point b)
        {
            // Расстояние между точками a и b, возведенное в квадрат
            double abSquared = Math.Pow(b.X - a.X, 2) + Math.Pow(b.Y - a.Y, 2);

            // Если a и b совпадают, возвращаем расстояние от p до a
            if (abSquared == 0.0)
            {
                return Math.Sqrt(Math.Pow(p.X - a.X, 2) + Math.Pow(p.Y - a.Y, 2));
            }

            // Проекция точки p на прямую, содержащую отрезок ab.
            // t - это параметр, который показывает, где находится проекция относительно отрезка.
            double t = ((p.X - a.X) * (b.X - a.X) + (p.Y - a.Y) * (b.Y - a.Y)) / abSquared;

            // Ограничиваем t в диапазоне [0, 1]. Если t < 0, проекция находится за точкой a. Если t > 1, за точкой b.
            t = Math.Max(0, Math.Min(1, t));

            // Вычисляем координаты точки проекции
            Point projection = new Point(a.X + t * (b.X - a.X), a.Y + t * (b.Y - a.Y));

            // Возвращаем расстояние от точки p до точки проекции
            return Math.Sqrt(Math.Pow(p.X - projection.X, 2) + Math.Pow(p.Y - projection.Y, 2));
        }

        /// <summary>
        /// Очищает весь холст.
        /// </summary>
        public void ClearCanvas()
        {
            this.Children.Clear();
        }
    }
}