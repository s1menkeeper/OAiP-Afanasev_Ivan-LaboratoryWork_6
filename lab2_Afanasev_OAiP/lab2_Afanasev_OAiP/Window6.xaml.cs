using System.Windows;

namespace lab2_Afanasev_OAiP
{
    public class Product
    {
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double Cost() => Price * Quantity;
    }

    public partial class Task6Window : Window
    {
        public Task6Window()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(tbPrice.Text, out double price) || price <= 0)
            {
                tbResult.Text = "Ошибка: цена должна быть > 0";
                return;
            }
            if (!int.TryParse(tbQuantity.Text, out int quantity) || quantity <= 0)
            {
                tbResult.Text = "Ошибка: количество должно быть > 0";
                return;
            }

            Product product = new Product { Price = price, Quantity = quantity };
            tbResult.Text = $"Стоимость: {product.Cost():F2} руб.";
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            Task5Window prev = new Task5Window();
            prev.Show();
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}