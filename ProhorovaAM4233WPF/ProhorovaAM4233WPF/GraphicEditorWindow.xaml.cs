using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;

namespace ProhorovaAM4233WPF
{
    public partial class GraphicEditorWindow : Window
    {
        public GraphicEditorWindow()
        {
            InitializeComponent();
            SetDrawingMode();

            inkCanvas.DefaultDrawingAttributes.Color = Colors.Black;
            inkCanvas.DefaultDrawingAttributes.Width = sliderSize.Value;
            inkCanvas.DefaultDrawingAttributes.Height = sliderSize.Value;
            inkCanvas.DefaultDrawingAttributes.StylusTip = StylusTip.Ellipse;

            sliderSize.ValueChanged += SliderSize_ValueChanged;
        }

        private void SliderSize_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (inkCanvas?.DefaultDrawingAttributes != null)
            {
                inkCanvas.DefaultDrawingAttributes.Width = e.NewValue;
                inkCanvas.DefaultDrawingAttributes.Height = e.NewValue;
             
            }
        }

        private void Color_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbColor.SelectedItem is ComboBoxItem selected && inkCanvas?.DefaultDrawingAttributes != null)
            {
                switch (selected.Content.ToString())
                {
                    case "Черный":
                        inkCanvas.DefaultDrawingAttributes.Color = Colors.Black;
                        break;
                    case "Красный":
                        inkCanvas.DefaultDrawingAttributes.Color = Colors.Red;
                        break;
                    case "Синий":
                        inkCanvas.DefaultDrawingAttributes.Color = Colors.Blue;
                        break;
                    case "Зеленый":
                        inkCanvas.DefaultDrawingAttributes.Color = Colors.Green;
                        break;
                    case "Розовый":
                        inkCanvas.DefaultDrawingAttributes.Color = Colors.Pink;
                        break;
                    case "Желтый":
                        inkCanvas.DefaultDrawingAttributes.Color = Colors.Yellow;
                        break;
                    case "Бирюзовый":
                        inkCanvas.DefaultDrawingAttributes.Color = Colors.Turquoise;
                        break;
                    case "Фиолетовый":
                        inkCanvas.DefaultDrawingAttributes.Color = Colors.Violet;
                        break;
                }
            }
        }

        private void Mode_Changed(object sender, RoutedEventArgs e)
        {
            if (inkCanvas == null) return;

            if (rbDraw.IsChecked == true)
            {
                SetDrawingMode();
            }
            else if (rbEdit.IsChecked == true)
            {
                SetEditingMode();
            }
            else if (rbDeleteStroke.IsChecked == true)
            {
                SetDeletingByStrokeMode();
            }
            else if (rbDeletePoint.IsChecked == true)
            {
                SetDeletingByPointMode();
            }
        }

        private void SetDrawingMode()
        {
            inkCanvas.EditingMode = InkCanvasEditingMode.Ink;
            inkCanvas.Cursor = Cursors.Pen;
        }

        private void SetEditingMode()
        {
            inkCanvas.EditingMode = InkCanvasEditingMode.Select;
            inkCanvas.Cursor = Cursors.Arrow;
        }

        private void SetDeletingByStrokeMode()
        {
            inkCanvas.EditingMode = InkCanvasEditingMode.EraseByStroke;
            inkCanvas.Cursor = Cursors.Cross;
        }

        private void SetDeletingByPointMode()
        {
            inkCanvas.EditingMode = InkCanvasEditingMode.EraseByPoint;
            inkCanvas.Cursor = Cursors.Cross;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            inkCanvas.Strokes.Clear();
        }
    }
}