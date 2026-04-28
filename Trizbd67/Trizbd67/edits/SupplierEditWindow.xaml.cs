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
using System.Xml.Linq;

namespace Trizbd67.edits
{

    public partial class SupplierEditWindow : Window
    {
        private Supplier _supplier;
        private bool _isNew;
        public SupplierEditWindow(Supplier supplier)
        {
            InitializeComponent();
            _supplier = supplier;
            if (_supplier == null)
            {
                _supplier = new Supplier();
                _isNew = true;
            }
            else
            {
                SupName.Text = _supplier.Supplier_name;
               
                SupAddress.Text = _supplier.Address;
               
                SupPhone.Text = _supplier.Phone;
               
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var context = AptekaEntities.GetContext();

            _supplier.Supplier_name = SupName.Text;
            if (string.IsNullOrWhiteSpace(SupName.Text))
            {
                MessageBox.Show("Введите имя!");
                return;
            }
            _supplier.Address = SupAddress.Text;
            if (string.IsNullOrWhiteSpace(SupAddress.Text))
            {
                MessageBox.Show("Введите адресс!");
                return;
            }
            _supplier.Phone = SupPhone.Text;
            if (string.IsNullOrWhiteSpace(SupPhone.Text))
            {
                MessageBox.Show("Введите телефон!");
                return;
            }

            if (_isNew)
                context.Supplier.Add(_supplier);

            context.SaveChanges();

            DialogResult = true;
            MessageBox.Show("Сохранено!");
            Close();
        }
    }
}
