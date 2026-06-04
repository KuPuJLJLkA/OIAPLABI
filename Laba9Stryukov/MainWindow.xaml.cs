using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Laba9Stryukov
{
    public partial class MainWindow : Window
    {
        private Context _context;
        public static RichTextBox sortingList;
        private bool _isUpdating = false;

        public MainWindow()
        {
            InitializeComponent();
            sortingList = rtbVisualization;
        }

        private void sliderCount_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isUpdating || txtCount == null) return;
            _isUpdating = true;

            try
            {
                int value = (int)sliderCount.Value;
                if (txtCount != null)
                    txtCount.Text = value.ToString();
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void txtCount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdating || sliderCount == null || txtCount == null) return;
            _isUpdating = true;

            try
            {
                if (int.TryParse(txtCount.Text, out int value))
                {
                    if (value < sliderCount.Minimum)
                        value = (int)sliderCount.Minimum;
                    if (value > sliderCount.Maximum)
                        value = (int)sliderCount.Maximum;

                    sliderCount.Value = value;
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int size = sliderCount != null ? (int)sliderCount.Value : 50;
                Random random = new Random();
                Context.array = new int[size];
                for (int i = 0; i < size; i++)
                {
                    Context.array[i] = random.Next(0, 100);
                }

                string arrayInfo = string.Join(" ", Context.array);
                if (txtArrayInfo != null)
                    txtArrayInfo.Text = arrayInfo;

                if (sortingList != null)
                {
                    sortingList.Document.Blocks.Clear();
                    sortingList.AppendText("=== ГЕНЕРАЦИЯ МАССИВА ===\n");
                    sortingList.AppendText($"Сгенерирован массив из {size} элементов:\n");
                    sortingList.AppendText(arrayInfo + "\n\n");
                    sortingList.AppendText("Готов к сортировке...\n");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSort_Click(object sender, RoutedEventArgs e)
        {
            if (Context.array == null || Context.array.Length == 0)
            {
                MessageBox.Show("Массив пуст! Сгенерируйте или загрузите массив.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (Context.array.Length == 1)
            {
                MessageBox.Show("Массив из одного элемента уже отсортирован!");
                return;
            }

            SortingData.Reset();

            try
            {
                int[] originalArray = (int[])Context.array.Clone();

                bool isAscending = rbAscending != null && rbAscending.IsChecked == true;
                string sortOrderText = isAscending ? "по возрастанию" : "по убыванию";

                if (sortingList != null)
                {
                    sortingList.AppendText("\n=== НАЧАЛО СОРТИРОВКИ ===\n");
                    string sortMethod = rbSelectionSort != null && rbSelectionSort.IsChecked == true ? "Метод выбора" : "Метод Шелла";
                    sortingList.AppendText($"Метод: {sortMethod}\n");
                    sortingList.AppendText($"Порядок: {sortOrderText}\n");
                    sortingList.AppendText($"Исходный массив: {string.Join(" ", originalArray)}\n\n");
                }

                IStrategy strategy = null;

                if (rbSelectionSort.IsChecked == true)
                {
                    strategy = new SelectionSort();
                }
                else if (rbShellSort.IsChecked == true)
                {
                    strategy = new ShellSort();
                }

                if (strategy == null)
                {
                    MessageBox.Show("Выберите метод сортировки");
                    return;
                }

                _context = new Context(strategy);
                _context.ExecuteAlgorithm();

                if (!isAscending)
                {
                    Array.Reverse(Context.array);
                }

                if (txtArrayInfo != null)
                    txtArrayInfo.Text = string.Join(" ", originalArray);
                if (txtResult != null)
                    txtResult.Text = string.Join(" ", Context.array);

                if (sortingList != null)
                {
                    sortingList.AppendText($"\n=== РЕЗУЛЬТАТ ===\n");
                    sortingList.AppendText($"Отсортированный массив ({sortOrderText}): {string.Join(" ", Context.array)}\n");
                    sortingList.AppendText($"\nСтатистика:\n");
                    sortingList.AppendText($"  Сравнений: {SortingData.comparison}\n");
                    sortingList.AppendText($"  Перестановок: {SortingData.permutation}\n");
                    sortingList.AppendText($"  Время: {SortingData.time}\n");
                }

                if (txtComparisons != null)
                    txtComparisons.Text = "Сравнений: " + SortingData.comparison;
                if (txtPermutations != null)
                    txtPermutations.Text = "Перестановок: " + SortingData.permutation;
                if (txtTime != null)
                    txtTime.Text = "Время: " + SortingData.time;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сортировки: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnLoadFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sortingList != null)
                {
                    sortingList.Document.Blocks.Clear();
                    sortingList.AppendText("=== ЗАГРУЗКА ИЗ ФАЙЛА ===\n");
                }
                FileOperations.ReadFile(sortingList);

                if (Context.array != null && Context.array.Length > 0)
                {
                    if (txtArrayInfo != null)
                        txtArrayInfo.Text = string.Join(" ", Context.array);

                    _isUpdating = true;
                    if (sliderCount != null)
                        sliderCount.Value = Context.array.Length;
                    if (txtCount != null)
                        txtCount.Text = Context.array.Length.ToString();
                    _isUpdating = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSaveFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Context.array == null || Context.array.Length == 0)
                {
                    MessageBox.Show("Нет данных для сохранения! Сгенерируйте или отсортируйте массив.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Текстовые файлы (*.txt)|*.txt",
                    Title = "Сохранить массив",
                    FileName = "array"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string content = string.Join(" ", Context.array);
                    System.IO.File.WriteAllText(saveFileDialog.FileName, content, Encoding.UTF8);

                    MessageBox.Show("Массив успешно сохранён!", "Готово",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCompare_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] sizes = { 10, 100, 150 };
                StringBuilder report = new StringBuilder();
                report.AppendLine("=== СРАВНИТЕЛЬНЫЙ АНАЛИЗ ===\n");

                foreach (int size in sizes)
                {
                    report.AppendLine($"Размер массива: {size}");
                    report.AppendLine(new string('-', 40));

                    GenerateRandomArray(size);
                    SortingData.Reset();
                    _context = new Context(new SelectionSort());
                    _context.ExecuteAlgorithm();
                    report.AppendLine("Метод выбора:");
                    report.AppendLine($"  Сравнений: {SortingData.comparison}");
                    report.AppendLine($"  Перестановок: {SortingData.permutation}");
                    report.AppendLine($"  Время: {SortingData.time}");
                    report.AppendLine();

                    GenerateRandomArray(size);
                    SortingData.Reset();
                    _context = new Context(new ShellSort());
                    _context.ExecuteAlgorithm();
                    report.AppendLine("Метод Шелла:");
                    report.AppendLine($"  Сравнений: {SortingData.comparison}");
                    report.AppendLine($"  Перестановок: {SortingData.permutation}");
                    report.AppendLine($"  Время: {SortingData.time}");
                    report.AppendLine();
                    report.AppendLine();
                }

                var compareWindow = new Window
                {
                    Title = "Сравнительный анализ",
                    Width = 600,
                    Height = 500,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = this
                };

                var richTextBox = new RichTextBox
                {
                    IsReadOnly = true,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    Margin = new Thickness(10)
                };
                richTextBox.Document.Blocks.Clear();
                richTextBox.AppendText(report.ToString());

                compareWindow.Content = richTextBox;
                compareWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сравнительного анализа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {

            Context.array = null;


            if (txtArrayInfo != null)
                txtArrayInfo.Text = "";
            if (txtResult != null)
                txtResult.Text = "";

            if (txtComparisons != null)
                txtComparisons.Text = "Сравнений: 0";
            if (txtPermutations != null)
                txtPermutations.Text = "Перестановок: 0";
            if (txtTime != null)
                txtTime.Text = "Время: 00:00:00";

            if (sortingList != null)
            {
                sortingList.Document.Blocks.Clear();
                sortingList.AppendText("=== ЗНАЧЕНИЯ ОЧИЩЕНЫ ===\n");
                sortingList.AppendText("Готов к работе...\n");
            }


            _isUpdating = true;
            if (sliderCount != null)
                sliderCount.Value = 50;
            if (txtCount != null)
                txtCount.Text = "50";
            _isUpdating = false;
        }

        private void btnAnalysis_Click(object sender, RoutedEventArgs e)
        {

            if (Context.array == null || Context.array.Length == 0)
            {
                MessageBox.Show("Массив не задан! Сначала сгенерируйте или загрузите массив.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AnalysisWindow analysisWindow = new AnalysisWindow();
            analysisWindow.Owner = this;
            analysisWindow.ShowDialog();
        }
        private void GenerateRandomArray(int size)
        {
            Random rand = new Random();
            Context.array = new int[size];
            for (int i = 0; i < size; i++)
            {
                Context.array[i] = rand.Next(0, 100);
            }
        }
    }
}
