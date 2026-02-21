using System;
using System.Collections.Generic;
using System.Windows;

namespace lab2_Afanasev_OAiP
{
    public partial class Task3Window : Window
    {
        public Task3Window()
        {
            InitializeComponent();
        }

        private void Find_Click(object sender, RoutedEventArgs e)
        {
            string input = tbArray.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                tbResult.Text = "Ошибка: введите числа";
                return;
            }

            string[] parts = input.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            List<int> numbers = new List<int>();

            foreach (string part in parts)
            {
                if (int.TryParse(part, out int num))
                {
                    numbers.Add(num);
                }
                else
                {
                    tbResult.Text = $"Ошибка: '{part}' - не число";
                    return;
                }
            }

            int[] arr = numbers.ToArray();
            int min = arr[0], max = arr[0];
            int minIndex = 0, maxIndex = 0;

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                    minIndex = i;
                }
                if (arr[i] > max)
                {
                    max = arr[i];
                    maxIndex = i;
                }
            }

            tbResult.Text = $"Минимальный: {min} (индекс {minIndex})\nМаксимальный: {max} (индекс {maxIndex})";
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            Task2Window prev = new Task2Window();
            prev.Show();
            Close();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            Task4Window next = new Task4Window();
            next.Show();
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}