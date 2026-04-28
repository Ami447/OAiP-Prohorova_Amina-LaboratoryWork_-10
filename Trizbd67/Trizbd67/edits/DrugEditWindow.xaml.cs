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

namespace Trizbd67.edits
{

    public partial class DrugEditWindow : Window
    {
        private Drug _drug;
        private bool _isNew;

        public DrugEditWindow(Drug drug)
        {
            InitializeComponent();

            _drug = drug;

            if (_drug == null)
            {
                _drug = new Drug();
                _isNew = true;
            }
            else
            {
                TbName.Text = _drug.Drug_name;
                TbForm.Text = _drug.Form;
                TbPrescription.Text = _drug.Prescription.ToString();
                TbManufacturer.Text = _drug.Manufacturer;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var context = AptekaEntities.GetContext();

            _drug.Drug_name = TbName.Text;
            if (string.IsNullOrWhiteSpace(TbName.Text))
            {
                MessageBox.Show("Введите название!");
                return;
            }
            _drug.Form = TbForm.Text;
            if (string.IsNullOrWhiteSpace(TbForm.Text))
            {
                MessageBox.Show("Введите форму выпуска!");
                return;
            }
            _drug.Prescription = TbPrescription.Text;
            if (string.IsNullOrWhiteSpace(TbPrescription.Text))
            {
                MessageBox.Show("Введите описание!");
                return;
            }
            _drug.Manufacturer = TbManufacturer.Text;
            if (string.IsNullOrWhiteSpace(TbManufacturer.Text))
            {
                MessageBox.Show("Введите название производителя!");
                return;
            }
            if (_isNew)
                context.Drug.Add(_drug);

            context.SaveChanges();

            DialogResult = true;
            MessageBox.Show("Сохранено!");
            Close();
        }
    }
}
