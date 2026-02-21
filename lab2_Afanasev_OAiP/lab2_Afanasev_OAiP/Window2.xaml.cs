using System;
using System.Windows;

namespace lab2_Afanasev_OAiP
{
    public partial class Task2Window : Window
    {
        public Task2Window()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbN.Text, out int n) || n < 1)
            {
                tbResult.Text = "Ошибка: введите целое число ≥ 1";
                return;
            }
            if (n > 13)
            {
                tbResult.Text = "n > 13 - слишком большой результат";
                return;
            }

            long sum = 0;
            for (int i = 1; i <= n; i++)
            {
                long product = 1;
                for (int j = i; j <= 2 * i; j++)
                {
                    product *= j;
                }
                sum += product;
            }
            tbResult.Text = $"Результат: {sum}";
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            Task1Window prev = new Task1Window();
            prev.Show();
            Close();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            Task3Window next = new Task3Window();
            next.Show();
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}