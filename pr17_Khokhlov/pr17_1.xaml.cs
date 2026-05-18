using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace pr17_Khokhlov
{
    /// <summary>
    /// Логика взаимодействия для pr17_1.xaml
    /// </summary>
    public partial class pr17_1 : Page
    {
        public pr17_1()
        {
            InitializeComponent();
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (openFileDialog.ShowDialog() == true)
            {
                FilePathTextBox.Text = openFileDialog.FileName;
            }
        }

        private void CountButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchWordTextBox.Text))
            {
                ResultTextBox.Text = "Введите слово для поиска";
                return;
            }

            try
            {
                string text = GetText();
                if (string.IsNullOrWhiteSpace(text))
                {
                    ResultTextBox.Text = "Текст пуст";
                    return;
                }
                string searchWord = SearchWordTextBox.Text;
                int count = CountWord(text, searchWord);
                ResultTextBox.Text = count > 0
                    ? $"Найдено {count} вхождений слова \"{searchWord}\""
                    : $"Слово \"{searchWord}\" не найдено";
            }
            catch (Exception ex)
            {
                ResultTextBox.Text = $"Ошибка: {ex.Message}";
            }
        }

        private string GetText()
        {
            if (InputTextRadio.IsChecked == true)
                return TextInputTextBox.Text;
            else
                return File.ReadAllText(FilePathTextBox.Text);
        }

        private int CountWord(string text, string searchWord)
        {
            char[] separators = " .,;:!?-()\n\r\t".ToCharArray();
            var words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            return words.Count(w => string.Equals(w, searchWord, StringComparison.OrdinalIgnoreCase));
        }
    }
}
