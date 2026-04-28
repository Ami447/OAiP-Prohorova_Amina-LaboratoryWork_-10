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

namespace Trizbd67
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
           
        }

        private void Drug_Click(object sender, RoutedEventArgs e)
        {
            new DrugWindow().Show();
            Close();
        }

        private void Supplier_Click(object sender, RoutedEventArgs e)
        {
            new SupplierWindow().Show();
            Close();
        }

        private void Customer_Click(object sender, RoutedEventArgs e)
        {
            new CustomerWindow().Show();
            Close();
        }
    }
}
