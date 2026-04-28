using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace ProhorovaAM4233WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenEditor_Click(object sender, RoutedEventArgs e)
        {
            GraphicEditorWindow editorWindow = new GraphicEditorWindow();
            editorWindow.Owner = this;
            editorWindow.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Lavender_Click(object sender, RoutedEventArgs e)
        {
            MainBorder.Background = new SolidColorBrush(Colors.Lavender);
        }

        private void Blue_Click(object sender, RoutedEventArgs e)
        {
            MainBorder.Background = new SolidColorBrush(Colors.LightBlue);
        }

        private void DarkBlue_Click(object sender, RoutedEventArgs e)
        {
            MainBorder.Background = new SolidColorBrush(Colors.DarkBlue);
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Разработчик: Прохорова Амина 4233");
        }


        private void OpenEditor_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Открыть графический редактор";
        }

        private void OpenEditor_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void Exit_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Закрыть программу";
        }

        private void Exit_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void Lavender_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Сделать фон лавандовым";
        }

        private void Lavender_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void Blue_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Сделать фон голубым";
        }

        private void Blue_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void DarkBlue_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Сделать фон темно-синим";
        }

        private void DarkBlue_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void About_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Информация о разработчике";
        }

        private void About_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

       

        private void btnExit_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Закрыть программу";
        }

        private void btnExit_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void btnLavender_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Сделать фон лавандовым";
        }

        private void btnLavender_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void btnBlue_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Сделать фон голубым";
        }

        private void btnBlue_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void btnDarkBlue_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Сделать фон темно-синим";
        }

        private void btnDarkBlue_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }

        private void btnAbout_MouseEnter(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Информация о разработчике";
        }

        private void btnAbout_MouseLeave(object sender, MouseEventArgs e)
        {
            StatusText.Text = "Готов";
        }
    }
}