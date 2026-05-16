using System;
using System.Windows;
using berestov.Models;

namespace berestov.Windows
{
    public partial class AddEditProductWindow : Window
    {
        public Product Product { get; set; }

        public AddEditProductWindow(Product product = null)
        {
            InitializeComponent();

            if (product != null)
            {
                Product = product;
                txtName.Text = product.Name;
                txtCategory.Text = product.Category;
                txtManufacturer.Text = product.Manufacturer;
                txtSupplier.Text = product.Supplier;
                txtPrice.Text = product.Price.ToString();
                txtStock.Text = product.Stock.ToString();
                txtDiscount.Text = product.Discount.ToString();
            }
            else
            {
                Product = new Product();
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Наименование обязательно");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть положительным числом");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Остаток должен быть целым неотрицательным числом");
                return;
            }

            if (!double.TryParse(txtDiscount.Text, out double discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть числом от 0 до 100");
                return;
            }

            Product.Name = txtName.Text.Trim();
            Product.Category = txtCategory.Text.Trim();
            Product.Manufacturer = txtManufacturer.Text.Trim();
            Product.Supplier = txtSupplier.Text.Trim();
            Product.Price = price;
            Product.Stock = stock;
            Product.Discount = discount;

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}