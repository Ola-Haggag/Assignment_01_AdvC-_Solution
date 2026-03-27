using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//Complete Exercise - Create a generic Cache<TKey,
//TValue > with Add, Get, Remove, Contains,
//and expiration support
namespace Assignment_01_AdvC_
{
    internal class Cache<TKey, TValue>
    {
        public class CacheItem
        {
            public TValue Value { get; set; }
            public DateTime ExpirationTime { get; set; }
        }
        private  Dictionary<TKey, CacheItem> _Cache = new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, int seconds)
        {
            _Cache[key] = new CacheItem
            {
                Value = value,
                ExpirationTime = DateTime.Now.AddSeconds(seconds)
            };
        }
        public TValue Get(TKey key)
        {
            if (_Cache.ContainsKey(key))
            {
                var item = _Cache[key];
                if(DateTime.Now <= item.ExpirationTime)
                    return item.Value;
                else
                    _Cache.Remove(key);
            }
            return default(TValue);
        }

        public void Remove(TKey key)
        {
            _Cache.Remove(key);
        }
        public bool Contains(TKey key)
        {
            if (_Cache.ContainsKey(key))
            {
                var item = _Cache[key];
                if (DateTime.Now <= item.ExpirationTime)
                    return true;
                else
                    _Cache.Remove(key);
            }
            return false;
        }
    }
}
