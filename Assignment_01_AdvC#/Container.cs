using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_AdvC_
{
    public class Container<T>
    {
        private T Value;
        public void Add(T value)
        {
            Value = value;
        }
        public T Get()
        {
            return Value;
        }
    }
}


