using System.Windows;
using System.Windows.Controls;

namespace lab2_Afanasev_OAiP
{
    public partial class Task1Window : Window
    {
        public Task1Window()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(tbMinutes.Text, out double minutes) || minutes <= 0)
            {
                tbResult.Text = "Ошибка: введите положительное число!";
                return;
            }
            if (cbDay.SelectedItem == null)
            {
                tbResult.Text = "Ошибка: выберите день недели!";
                return;
            }

            double price = minutes * 2.5;
            ComboBoxItem item = (ComboBoxItem)cbDay.SelectedItem;

            if (item.Content.ToString() == "Воскресенье")
            {
                price *= 0.8;
                tbResult.Text = $"Стоимость со скидкой: {price:F2} руб.";
            }
            else
            {
                tbResult.Text = $"Стоимость: {price:F2} руб.";
            }
        }
        private void Next_Click(object sender, RoutedEventArgs e)
        {
            Task2Window next = new Task2Window();
            next.Show();
            Close();
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}