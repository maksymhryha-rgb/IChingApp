using IChingApp.Views;
using System.Windows;

namespace IChingApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new OraclePage());
        }

        private void BtnOracle_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OraclePage());
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new HistoryPage());
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AboutPage());
        }
    }
}