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
using System.Windows.Shapes;
using Trizbd67.edits;

namespace Trizbd67
{
    public partial class DrugWindow : Window
    {
        public DrugWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            DataGridDrug.ItemsSource = AptekaEntities.GetContext().Drug.ToList();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new DrugEditWindow(null);

            if (window.ShowDialog() == true)
                LoadData();
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = DataGridDrug.SelectedItem as Drug;

            if (selected == null) return;

            var window = new DrugEditWindow(selected);

            if (window.ShowDialog() == true)
                LoadData();
        }
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selected = DataGridDrug.SelectedItem as Drug;

            if (selected == null) return;

            var result = MessageBox.Show( "Удалить запись?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            var context = AptekaEntities.GetContext();

            context.Drug.Remove(selected);
            context.SaveChanges();

            LoadData();
        }
    }
}
