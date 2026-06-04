using System;
using System.Diagnostics;
using System.Windows.Controls;

namespace Laba9Stryukov
{
    public class ShellSort : IStrategy
    {
        public int[] Algorithm(int[] array, bool flag)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();

            var richTextBox = GetRichTextBox();
            richTextBox.Document.Blocks.Clear();
            richTextBox.AppendText("Начата сортировка методом Шелла!\n");
            richTextBox.AppendText($"Исходный массив: {string.Join(" ", array)}\n\n");

            for (int gap = array.Length / 2; gap > 0; gap /= 2)
            {
                richTextBox.AppendText($"\n=== Интервал = {gap} ===\n");

                for (int i = gap; i < array.Length; i++)
                {
                    int value = array[i];
                    int position = i;

                    while (position >= gap)
                    {
                        SortingData.comparison++;
                        SortingData.AddItems(richTextBox,
                            array[position - gap],
                            value);

                        if (array[position - gap] <= value)
                            break;

                        SortingData.permutation++;

                        array[position] = array[position - gap];

                        richTextBox.AppendText(
                            $"Перемещение элемента {array[position - gap]} -> {position}\n");

                        position -= gap;
                    }

                    array[position] = value;
                }

                richTextBox.AppendText(
                    $"\nМассив после интервала {gap}: {string.Join(" ", array)}\n");
            }

            timer.Stop();
            var getTime = timer.Elapsed;
            SortingData.time = string.Format("{0:00}:{1:00}:{2:00}",
                getTime.Hours, getTime.Minutes, getTime.Seconds);

            richTextBox.AppendText($"\n=== СОРТИРОВКА ЗАВЕРШЕНА ===\n");
            richTextBox.AppendText($"Отсортированный массив: {string.Join(" ", array)}\n");

            return array;
        }

        private RichTextBox GetRichTextBox()
        {
            return MainWindow.sortingList;
        }
    }
}
