using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace pr17_Khokhlov
{
    /// <summary>
    /// Логика взаимодействия для pr17_2.xaml
    /// </summary>
    public partial class pr17_2 : Page
    {
        private const string OutputFileName = "result_array.txt";
        public pr17_2()
        {
            InitializeComponent();
        }
        private void ProcessDigits(string[] array)
        {
            var digits = array
                .SelectMany(s => s.ToCharArray())
                .Where(c => char.IsDigit(c))
                .ToList();

            DigitsResultTextBox.Text = $"Количество цифр: {digits.Count}\n" +
                                       $"Цифры: {string.Join(", ", digits)}";
        }
        private void ProcessBeforeSlash(string[] array)
        {
            var beforeSlash = array
                .TakeWhile(s => !s.Contains("/"))
                .ToList();

            BeforeSlashResultTextBox.Text = beforeSlash.Any()
                ? string.Join(", ", beforeSlash)
                : "Нет элементов до '/'";
        }
        private void ProcessAfterSlash(string[] array)
        {
            int slashIndex = -1;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].Contains("/"))
                {
                    slashIndex = i;
                    break;
                }
            }
            if (slashIndex == -1)
            {
                AfterSlashResultTextBox.Text = "Символ '/' не найден";
                return;
            }
            var afterSlash = array.Skip(slashIndex + 1).ToList();
            if (!afterSlash.Any())
            {
                AfterSlashResultTextBox.Text = "Нет элементов после '/'";
                return;
            }
            var transformed = afterSlash
                .Select(s => ReverseCase(s))
                .ToList();
            AfterSlashResultTextBox.Text = $"Исходные: {string.Join(", ", afterSlash)}\n" +
                                           $"Изменённые: {string.Join(", ", transformed)}";
            File.WriteAllText(OutputFileName, string.Join(Environment.NewLine, transformed));
        }
        private string ReverseCase(string input)
        {
            return new string(input.Select(c =>
        char.IsLower(c) ? char.ToUpper(c) :
        char.IsUpper(c) ? char.ToLower(c) :
        c).ToArray());
        }

        private void ProcessButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string input = InputArrayTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(input))
                {
                    StatusTextBlock.Text = "Ошибка: введите массив строк";
                    return;
                }
                string[] array = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                ProcessDigits(array);
                ProcessBeforeSlash(array);
                ProcessAfterSlash(array);
                StatusTextBlock.Text = $"Готово. Результаты в файле: {OutputFileName}";
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InputArrayTextBox.Clear();
            DigitsResultTextBox.Clear();
            BeforeSlashResultTextBox.Clear();
            AfterSlashResultTextBox.Clear();
            StatusTextBlock.Text = "Очищено";
        }
    }
}
