using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace osnv_pr17
{
    public partial class Task3Page : Page
    {
        public Task3Page() => InitializeComponent();

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            tbError.Text = string.Empty;
            FrequencyGrid.ItemsSource = null;
            NewArrayGrid.ItemsSource = null;

            string input = tbInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                tbError.Text = "Введите числа!";
                return;
            }
            
            string[] parts = input.Split(new char[] { ';' },
                                         StringSplitOptions.RemoveEmptyEntries);

            List<double> numbers = new List<double>();

            foreach (string part in parts)
            {
                string normalized = part.Trim().Replace(',', '.');

                if (double.TryParse(normalized,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double num))
                {
                    numbers.Add(num);
                }
                else
                {
                    tbError.Text = $"Не удалось распознать число: \"{part.Trim()}\"";
                    return;
                }
            }

            if (numbers.Count == 0)
            {
                tbError.Text = "Массив пуст.";
                return;
            }

            var frequencyQuery = numbers
                .GroupBy(n => n)
                .Select(g => new FloatNumber
                {
                    Value = g.Key,
                    Frequency = g.Count()
                })
                .ToList();

            FrequencyGrid.ItemsSource = frequencyQuery;
            var newArrayQuery = numbers
                .Join(
                    frequencyQuery,
                    n => n,
                    f => f.Value,
                    (n, f) => new FloatNumber
                    {
                        Value = n,
                        Frequency = f.Frequency
                    }
                )
                .ToList();

            NewArrayGrid.ItemsSource = newArrayQuery;
        }
    }
}