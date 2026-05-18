using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.IO;
namespace pr17_1_Nizov // задание 2
{
    public partial class Page1 : Page 
    {
        public Page1()
        {
            InitializeComponent();
        }

        private void BtnProcess_Click(object sender, RoutedEventArgs e)
        {
            string[] arr = txtArray.Text.Split(',').Select(x => x.Trim()).ToArray();
            string all = string.Concat(arr);

            var digits = all.Where(char.IsDigit).ToList();
            lblDigits.Text = digits.Count > 0
                ? $"А) Цифры: {string.Join(", ", digits)} | Количество: {digits.Count}"
                : "А) Цифры: нет";

            var before = arr.TakeWhile(x => !x.Contains("/"));
            lblBeforeSlash.Text = before.Any()
                ? $"Б) Элементы до '/': {string.Join(", ", before)}"
                : "Б) Элементы до '/': нет";

            int index = -1;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].Contains("/"))
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0 && index + 1 < arr.Length)
            {
                var after = arr.Skip(index + 1).Select(x => new string(x.Select(c => char.IsLower(c) ? char.ToUpper(c) : char.ToLower(c)).ToArray()));
                lblAfterSlash.Text = $"В) Элементы после '/' (регистр изменен): {string.Join(", ", after)}";
                File.WriteAllLines("result.txt", after);
            }
            else
            {
                lblAfterSlash.Text = "В) Элементы после '/': нет";
            }
        }
    }
}
