using System.Linq;
using System.Windows;
using System.IO; 

namespace pr17_1_Nizov
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
           
        }
        private void Menu1_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Page2());
        }private void Menu2_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Page1());
        }

       
    }
}
