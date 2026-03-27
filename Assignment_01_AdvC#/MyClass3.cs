using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_AdvC_
{
    internal class MyClass3<T> where T : IComparable<T>
    {
        public T FindMax(T a , T b)
        {
            return a.CompareTo(b) > 0 ? a : b;
        }
    }
}
