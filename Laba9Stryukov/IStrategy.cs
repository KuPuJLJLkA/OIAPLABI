using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba9Stryukov
{
    public interface IStrategy
    {
        int[] Algorithm(int[] array, bool ascending = true);
    }
}

