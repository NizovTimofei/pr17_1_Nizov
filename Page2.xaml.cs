using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.IO;

namespace pr17_1_Nizov // заданеи1
{
    public partial class Page2 : Page
    {
        public Page2()
        {
            InitializeComponent();
            txtText.Text = File.ReadAllText("test.txt");
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string word = txtSearchWord.Text;
            string[] words = txtText.Text.Split(' ', '.', ',', '!', '?', ';', ':', '\n', '\r');

            int count = words.Count(w => w.ToLower() == word.ToLower());

            lblResult.Text = $"Были найдены {count} вхождений поискового запроса \"{word}\"";
        }
    }
}
