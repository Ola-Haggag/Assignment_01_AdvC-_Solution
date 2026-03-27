using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_AdvC_
{
    internal class MyClass2<T> where T : class
    {
        public T Value;
        public MyClass2(T value) 
        {
            Value = value;
        }
    }
}
