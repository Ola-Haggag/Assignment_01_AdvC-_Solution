using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_01_AdvC_
{
    internal class SafeList<T>
    {
        private readonly List<T> items = [];
         public void Add(T item)
         {
            items.Add(item);
         }
        public T GetItemAt(int index)
        {
            if(index >= 0 && index < items.Count)
            {
                return items[index];
            }
            else
            {
                return default(T);
            }
        }
    }
}
