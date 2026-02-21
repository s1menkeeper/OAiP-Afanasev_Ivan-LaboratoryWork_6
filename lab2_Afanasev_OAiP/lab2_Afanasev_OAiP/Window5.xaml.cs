using System;
using System.Text;
using System.Windows;

namespace lab2_Afanasev_OAiP
{
    public partial class Task5Window : Window
    {
        public Task5Window()
        {
            InitializeComponent();
        }

        private void Transpose_Click(object sender, RoutedEventArgs e)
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
            if (rows > 8 || cols > 8)
            {
                tbResult.Text = "Слишком большой размер. Введите ≤ 8";
                return;
            }

            double[,] original = new double[rows, cols];
            Random rnd = new Random();

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    original[i, j] = rnd.NextDouble() * 4 - 2;

            double[,] transposed = new double[cols, rows];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    transposed[j, i] = original[i, j];

            StringBuilder sbOrig = new StringBuilder();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    sbOrig.Append($"{original[i, j],6:F2} ");
                sbOrig.AppendLine();
            }
            tbOriginal.Text = sbOrig.ToString();

            StringBuilder sbTrans = new StringBuilder();
            for (int i = 0; i < cols; i++)
            {
                for (int j = 0; j < rows; j++)
                    sbTrans.Append($"{transposed[i, j],6:F2} ");
                sbTrans.AppendLine();
            }
            tbTransposed.Text = sbTrans.ToString();

            tbResult.Text = "Транспонирование выполнено";
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            Task4Window prev = new Task4Window();
            prev.Show();
            Close();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            Task6Window next = new Task6Window();
            next.Show();
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}