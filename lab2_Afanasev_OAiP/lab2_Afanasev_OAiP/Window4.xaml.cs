using System;
using System.Text;
using System.Windows;

namespace lab2_Afanasev_OAiP
{
    public partial class Task4Window : Window
    {
        public Task4Window()
        {
            InitializeComponent();
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbRows.Text, out int rows) || rows <= 0)
            {
                tbResult.Text = "Ошибка: строки должны быть > 0";
                return;
            }
            if (!int.TryParse(tbCols.Text, out int cols) || cols <= 0)
            {
                tbResult.Text = "Ошибка: столбцы должны быть > 0";
                return;
            }
            if (rows > 20 || cols > 20)
            {
                tbResult.Text = "Слишком большой размер. Введите ≤ 20";
                return;
            }

            int[,] matrix = new int[rows, cols];
            Random rnd = new Random();

            StringBuilder sb = new StringBuilder();
            int count = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = rnd.Next(0, 1000);
                    sb.Append(matrix[i, j].ToString().PadLeft(4));

                    if (matrix[i, j] >= 10 && matrix[i, j] <= 99)
                        count++;
                }
                sb.AppendLine();
            }

            tbMatrix.Text = sb.ToString();
            tbResult.Text = $"Двузначных чисел: {count}";
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            Task3Window prev = new Task3Window();
            prev.Show();
            Close();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            Task5Window next = new Task5Window();
            next.Show();
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}