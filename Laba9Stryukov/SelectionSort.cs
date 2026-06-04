using System;
using System.Diagnostics;
using System.Windows.Controls;


namespace Laba9Stryukov
{
    public class SelectionSort : IStrategy
    {
        public int[] Algorithm(int[] array, bool ascending)
        {
            Stopwatch watch = Stopwatch.StartNew();

            RichTextBox box = GetRichTextBox();
            box.Document.Blocks.Clear();

            box.AppendText("Запуск сортировки выбором\n");

            for (int current = 0; current < array.Length - 1; current++)
            {
                int target = current;

                for (int next = current + 1; next < array.Length; next++)
                {
                    SortingData.comparison++;

                    bool needReplace = ascending
                        ? array[next] < array[target]
                        : array[next] > array[target];

                    if (needReplace)
                    {
                        target = next;
                    }
                }

                if (target != current)
                {
                    SortingData.permutation++;

                    (array[current], array[target]) =
                        (array[target], array[current]);
                }
            }

            watch.Stop();

            SortingData.time =
                watch.Elapsed.ToString(@"hh\:mm\:ss");

            return array;
        }


        private RichTextBox GetRichTextBox()
        {
            return MainWindow.sortingList;
        }
    }
}

