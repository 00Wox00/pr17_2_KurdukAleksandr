using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;

namespace osnv_pr17
{
    public partial class Task4Page : Page
    {
        public Task4Page() => InitializeComponent();

        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            tbError.Text = string.Empty;
            tbStatus.Text = string.Empty;
            ResultGrid.ItemsSource = null;

            string path = tbFilePath.Text.Trim();

            if (!File.Exists(path))
            {
                tbError.Text = $"Файл не найден: {path}\nНажмите «Создать тестовый файл».";
                return;
            }

            if (!long.TryParse(tbMinPop.Text.Trim(), out long minPop))
            {
                tbError.Text = "Некорректное значение численности населения!";
                return;
            }
            List<Country> countries = new List<Country>();

            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                string trimmed = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmed)) continue;

                int lastSpace = trimmed.LastIndexOf(' ');
                if (lastSpace == -1)
                {
                    tbError.Text = $"Некорректная строка в файле: \"{trimmed}\"";
                    return;
                }

                string name = trimmed.Substring(0, lastSpace).Trim();
                string popStr = trimmed.Substring(lastSpace + 1).Trim();

                if (!long.TryParse(popStr, out long population))
                {
                    tbError.Text = $"Не удалось прочитать численность в строке: \"{trimmed}\"";
                    return;
                }

                countries.Add(new Country { Name = name, Population = population });
            }

            if (countries.Count == 0)
            {
                tbError.Text = "Файл пуст или не содержит корректных данных.";
                return;
            }

            var result = countries
                .Where(c => c.Population > minPop)
                .OrderBy(c => c.Name.Length)
                .ThenBy(c => c.Name)
                .ToList();

            if (result.Count == 0)
            {
                tbStatus.Text = $"Стран с населением больше {minPop:N0} не найдено.";
                return;
            }

            ResultGrid.ItemsSource = result;
            tbStatus.Text = $"Найдено стран: {result.Count}  |  порог: {minPop:N0}";
        }

        private void BtnCreateFile_Click(object sender, RoutedEventArgs e)
        {
            string path = tbFilePath.Text.Trim();

            if (string.IsNullOrWhiteSpace(path))
            {
                tbError.Text = "Укажите путь к файлу!";
                return;
            }

            string[] lines =
            {
                "Россия 146023195",
                "Сингапур 6058739",
                "США 335028178",
                "Франция 65790152",
                "Индия 1408044253",
                "Бразилия 215681045",
                "Египет 105838455"
            };

            File.WriteAllLines(path, lines);
            tbStatus.Text = "Тестовый файл создан: " + Path.GetFullPath(path);
            tbError.Text = string.Empty;
        }
    }
}