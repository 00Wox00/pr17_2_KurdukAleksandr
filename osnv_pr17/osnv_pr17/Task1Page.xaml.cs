using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace osnv_pr17
{
    public partial class Task1Page : Page
    {
        private static readonly char[] Separators =
            { ' ', '\n', '\r', '\t', '.', ',', '!', '?', ';', ':', '-', '"', '\'', '(', ')', '…'  };

        public Task1Page() => InitializeComponent();

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string path = tbFilePath.Text.Trim();
            string word = tbWord.Text.Trim(); 

            if (string.IsNullOrEmpty(word)) 
            {
                MessageBox.Show("Введите слово!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!File.Exists(path))
            {
                MessageBox.Show($"Файл не найден: {path}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int count = File.ReadAllText(path)
                .Split(Separators, System.StringSplitOptions.RemoveEmptyEntries)
                .Count(w => w.Equals(word, System.StringComparison.OrdinalIgnoreCase));

            tbResult.Text = count == 0
                ? $"Слово \"{word}\" не найдено."
                : $"Были найдены {count} вхождени(й) поискового запроса \"{word}\"";
        }
    }
}