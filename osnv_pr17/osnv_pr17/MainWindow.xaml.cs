using System.Windows;

namespace osnv_pr17
{
    public partial class MainWindow : Window
    {
        public MainWindow() { InitializeComponent(); MainFrame.Navigate(new Task1Page()); }

        private void Menu1_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new Task1Page());

        private void Menu2_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new Task2Page());

        private void Menu3_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new Task3Page());

        private void Menu4_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new Task4Page());

        private void MainFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {

        }
    }
}