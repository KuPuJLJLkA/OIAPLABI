using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Laba9Stryukov
{
    public static class SortingData
    {
        public static int comparison = 0;
        public static int permutation = 0;
        public static string time = "";

        public static void AddItems(RichTextBox sortingList, int first = -1, int second = -1)
        {
            string line = "";
            foreach (var item in Context.array)
            {
                if (item == first || item == second)
                    line += '[' + item.ToString() + ']' + " ";
                else
                    line += item.ToString() + " ";
            }
            sortingList.AppendText(line + System.Environment.NewLine);
        }

        public static string InputInfoAboutComparison(int first, int second)
        {
            return "Сравниваем " + first.ToString() + " и " + second.ToString() + '\n';
        }

        public static string InputInfoAboutPermutation(int first, int second)
        {
            return "Перестановка " + first.ToString() + " и " + second.ToString() + '\n';
        }

        public static void Reset()
        {
            (comparison, permutation, time) = (0, 0, string.Empty);
        }
    }
}
