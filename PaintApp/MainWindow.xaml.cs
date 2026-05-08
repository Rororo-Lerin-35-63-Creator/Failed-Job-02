// MainWindow.xaml.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PaintApp // <-- Убедитесь, что это пространство имен соответствует вашему проекту
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _isDrawingMode = true; // true - режим кисти, false - режим ластика

        public MainWindow()
        {
            InitializeComponent();

            // Устанавливаем начальные значения для холста
            // Важно: InitializeComponent() вызывается здесь.
            // После его вызова, все элементы XAML, включая drawingCanvas, должны быть проинициализированы.
            // Если исключение происходит здесь, то проблема может быть глубже.

            // Добавляем проверку на null, чтобы быть абсолютно уверенными
            if (drawingCanvas != null)
            {
                drawingCanvas.BrushColor = Colors.Black; // Начальный цвет
                drawingCanvas.BrushSize = sliderBrushSize.Value; // Начальный размер из слайдера

                // Устанавливаем начальный режим (кисть)
                drawingCanvas.SetMode(_isDrawingMode); // _isDrawingMode = true по умолчанию
            }
            else
            {
                // Этого сообщения в релизном приложении быть не должно.
                // Оно поможет при отладке, если drawingCanvas так и не инициализировался.
                MessageBox.Show("Ошибка: drawingCanvas не был проинициализирован!", "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Кисть".
        /// </summary>
        private void BtnDraw_Click(object sender, RoutedEventArgs e)
        {
            _isDrawingMode = true;
            // Проверяем на null перед использованием
            drawingCanvas?.SetMode(_isDrawingMode);
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Ластик".
        /// </summary>
        private void BtnErase_Click(object sender, RoutedEventArgs e)
        {
            _isDrawingMode = false;
            // Проверяем на null перед использованием
            drawingCanvas?.SetMode(_isDrawingMode);
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Очистить".
        /// </summary>
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем на null перед использованием
            drawingCanvas?.ClearCanvas();
        }

        /// <summary>
        /// Обработчик изменения значения слайдера размера кисти.
        /// </summary>
        private void SliderBrushSize_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Обновляем размер кисти в нашем CustomCanvas
            // Добавляем проверку на null
            if (drawingCanvas != null)
            {
                drawingCanvas.BrushSize = sliderBrushSize.Value;
            }
        }

        /// <summary>
        /// Обработчик выбора нового цвета из ComboBox.
        /// </summary>
        private void ComboBrushColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Проверяем, что ComboBox и его выбранный элемент не null
            if (comboBrushColor != null && comboBrushColor.SelectedItem is ComboBoxItem selectedItem)
            {
                // Получаем строковое значение цвета из атрибута Tag
                string colorName = selectedItem.Tag.ToString();

                try
                {
                    // Используем ColorConverter для безопасного преобразования строки в Color
                    Color selectedColor = (Color)ColorConverter.ConvertFromString(colorName);

                    // Добавляем проверку на null для drawingCanvas перед установкой цвета
                    if (drawingCanvas != null)
                    {
                        drawingCanvas.BrushColor = selectedColor; // Устанавливаем новый цвет кисти
                    }
                }
                catch (FormatException)
                {
                    // Обработка ошибки, если строка не является допустимым именем цвета
                    MessageBox.Show($"Не удалось распознать цвет: '{colorName}'. Пожалуйста, проверьте теги в ComboBox.", "Ошибка цвета", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (NullReferenceException) // Обработка случая, если drawingCanvas все же null
                {
                    MessageBox.Show("Ошибка: Невозможно установить цвет, так как холст не инициализирован.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}