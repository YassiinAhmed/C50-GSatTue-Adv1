using System;
using System.Collections.Generic;
using System.Text;

namespace ADV01Task.Generic_Class
{ 

    #region Q20

    internal class Cache<TKey, TValue>
    {
        private Dictionary<TKey, TValue> values = new Dictionary<TKey, TValue>();
        private Dictionary<TKey, DateTime> expiry = new Dictionary<TKey, DateTime>();

        public void Add(TKey key, TValue value, int seconds)
        {
            values[key] = value;
            expiry[key] = DateTime.Now.AddSeconds(seconds);
        }

        public bool Contains(TKey key)
        {
            if (!values.ContainsKey(key))
                return false;

            if (DateTime.Now >= expiry[key])
            {
                Remove(key);  
                return false;
            }

            return true;
        }

        public TValue Get(TKey key)
        {
            if (Contains(key))
                return values[key];

            return default(TValue);
        }

        public void Remove(TKey key)
        {
            values.Remove(key);
            expiry.Remove(key);
        }
    }
    #endregion
}
