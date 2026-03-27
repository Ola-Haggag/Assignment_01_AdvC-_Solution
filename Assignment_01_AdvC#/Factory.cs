using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_AdvC_
{
    internal class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
