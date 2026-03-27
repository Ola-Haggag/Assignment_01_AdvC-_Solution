using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_AdvC_
{
    internal class MyClass<T> where T : struct
    {
        public T Value;

        public MyClass(T value) 
        {
            Value = value;
        }
    }
}
