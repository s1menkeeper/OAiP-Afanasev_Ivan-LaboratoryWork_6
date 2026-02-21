using System.Windows;

namespace lab2_Afanasev_OAiP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Task1_Click(object sender, RoutedEventArgs e)
        {
            Task1Window win = new Task1Window();
            win.ShowDialog();
        }

        private void Task2_Click(object sender, RoutedEventArgs e)
        {
            Task2Window win = new Task2Window();
            win.ShowDialog();
        }

        private void Task3_Click(object sender, RoutedEventArgs e)
        {
            Task3Window win = new Task3Window();
            win.ShowDialog();
        }

        private void Task4_Click(object sender, RoutedEventArgs e)
        {
            Task4Window win = new Task4Window();
            win.ShowDialog();
        }

        private void Task5_Click(object sender, RoutedEventArgs e)
        {
            Task5Window win = new Task5Window();
            win.ShowDialog();
        }

        private void Task6_Click(object sender, RoutedEventArgs e)
        {
            Task6Window win = new Task6Window();
            win.ShowDialog();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}