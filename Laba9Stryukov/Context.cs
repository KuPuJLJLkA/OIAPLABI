using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba9Stryukov
{
    public class Context
    {
        private IStrategy _strategy;

        public static int[] array;

        public Context(IStrategy strategy)
        {
            _strategy = strategy;
        }

        public Context()
        {
        }

        public int[] ExecuteAlgorithm(bool ascending = true)
        {
            return _strategy.Algorithm(array, ascending);
        }
    }
}