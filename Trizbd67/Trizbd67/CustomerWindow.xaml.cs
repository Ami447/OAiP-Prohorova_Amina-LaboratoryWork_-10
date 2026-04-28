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
   
    public partial class CustomerWindow : Window
    {
        public CustomerWindow()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            DataGridCustomer.ItemsSource = AptekaEntities.GetContext().Customer.ToList();
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var window = new CustomerEditWindow(null);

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
            var selected = DataGridCustomer.SelectedItem as Customer;

            if (selected == null) return;

            var result = MessageBox.Show(
                "Удалить запись?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            var context = AptekaEntities.GetContext();

            context.Customer.Remove(selected);
            context.SaveChanges();

            LoadData();
        }
        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var selected = DataGridCustomer.SelectedItem as Customer;

            if (selected == null) return;

            var window = new CustomerEditWindow(selected);

            if (window.ShowDialog() == true)
                LoadData();
        }
    }
}
