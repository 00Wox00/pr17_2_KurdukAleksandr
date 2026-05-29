using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace osnv_pr17
{
    public partial class Task2Page : Page
    {
        private static readonly char[] CommaSep = { ',' };

        public Task2Page() => InitializeComponent();

        private string[] GetArray()
        {
            string input = tbInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) throw new Exception("Поле ввода пусто!");
            return input.Split(CommaSep, StringSplitOptions.RemoveEmptyEntries);
        }

        private void BtnDigits_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var digits = GetArray()
                    .Where(s => s.All(char.IsDigit))
                    .ToList();
                int totalDigits = digits.Sum(s => s.Length);
                tbResult.Text = $"Количество цифр: {totalDigits}\nЧисла: {string.Join(", ", digits)}";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        private void BtnBefore_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string[] arr = GetArray();

                if (!arr.Any(s => s.Contains('/')))
                {
                    tbResult.Text = "Символ '/' не найден. Весь массив:\n" + string.Join("\n", arr);
                    return;
                }

                var before = arr.TakeWhile(s => !s.Contains('/')).ToList();
                tbResult.Text = before.Any()
                    ? "Элементы до '/':\n" + string.Join("\n", before)
                    : "Элементов до '/' нет.";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        private void BtnAfter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string[] arr = GetArray();

                int idx = arr
                    .Select((s, i) => new { s, i })
                    .FirstOrDefault(x => x.s.Contains('/'))?.i ?? -1;

                if (idx == -1) { tbResult.Text = "Символ '/' не найден!"; return; }

                var after = arr.Skip(idx + 1).Select(InvertCase).ToList();

                if (!after.Any()) { tbResult.Text = "После '/' нет элементов."; return; }

                tbResult.Text = "После '/' (регистр инвертирован):\n" + string.Join("\n", after);

                string filePath = "result_task2.txt";
                File.WriteAllLines(filePath, after);
                tbStatus.Text = "Записано в: " + Path.GetFullPath(filePath);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }

        private static string InvertCase(string s) =>
            new string(s.Select(c => char.IsUpper(c) ? char.ToLower(c)
                                   : char.IsLower(c) ? char.ToUpper(c) : c).ToArray());
    }
}