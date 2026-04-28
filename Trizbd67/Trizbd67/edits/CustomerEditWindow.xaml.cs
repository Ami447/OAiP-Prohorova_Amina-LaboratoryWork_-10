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

    public partial class CustomerEditWindow : Window
    {
        private Customer _customer;
        private bool _isNew;
        public CustomerEditWindow(Customer customer)
        {
            InitializeComponent();
            _customer = customer;
            if (_customer == null)
            {
                _customer = new Customer();
                _isNew = true;
            }
            else
            {
                CusName.Text = _customer.Full_name;
                CusPhone.Text = _customer.Phone;
                CusDiscount.Text = _customer.Duscount.ToString();
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var context = AptekaEntities.GetContext();

            _customer.Full_name = CusName.Text;
            if (string.IsNullOrWhiteSpace(CusName.Text))
            {
                MessageBox.Show("Введите название!");
                return;
            }
            _customer.Phone = CusPhone.Text;
            if (string.IsNullOrWhiteSpace(CusPhone.Text))
            {
                MessageBox.Show("Введите телефон!");
                return;
            }
            int value;
            if (int.TryParse(CusDiscount.Text, out value))
            {
                _customer.Duscount = value;
            }
            else
            {
                MessageBox.Show("Введите число!");
                return;
            }


            if (_isNew)
                context.Customer.Add(_customer);

            context.SaveChanges();

            DialogResult = true;
            MessageBox.Show("Сохранено!");
            Close();
        }

    }
}
