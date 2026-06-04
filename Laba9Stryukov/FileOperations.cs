using Microsoft.Win32;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Laba9Stryukov
{
    public static class FileOperations
    {
        public static void ReadFile(RichTextBox sortingList)
        {
            var opf = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
            };

            if (opf.ShowDialog() == true)
            {
                try
                {
                    Context.array = File.ReadAllText(opf.FileName)
                        .Split(' ', ',', ';')
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Select(int.Parse)
                        .ToArray();

                    sortingList.Document.Blocks.Clear();
                    sortingList.AppendText("Массив: " + string.Join(" ", Context.array));
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public static void SaveFile(RichTextBox sortingList, string filePath)
        {
            var text = new TextRange(sortingList.Document.ContentStart,
                                      sortingList.Document.ContentEnd).Text;
            File.WriteAllText(filePath, text);
        }

        public static void SaveFileDialog(RichTextBox sortingList)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt",
            };

            if (saveDialog.ShowDialog() == true)
            {
                SaveFile(sortingList, saveDialog.FileName);
            }
        }
    }
}

