namespace assignment_01.Exercise
{
    internal class Cache<TKey, TValue> : SafeList<CacheItem<TKey, TValue>>
    {
        //SafeList<CacheItem<TKey, TValue>>[] CacheList = new SafeList<CacheItem<TKey, TValue>>();
        public void Add(TKey key, TValue value, TimeSpan expiration)
        {
            items.Add(new CacheItem<TKey, TValue>(key, value, expiration));
        }

        public List<CacheItem<TKey, TValue>> GetAll()
        {
            return items;
        }

        public CacheItem<TKey, TValue> GetItemByKey(TKey key)
        {
            foreach (CacheItem<TKey, TValue> item in items)
            {
                if (item.Key.Equals(key))
                {
                    return item;
                }
            }
            return default;
        }

        public bool Contains(TKey key)
        {
            if (GetItemByKey(key) != null)
            {
                return true;
            }
            return false;
        }

        public void Remove(TKey key)
        {
            CacheItem<TKey, TValue> item = GetItemByKey(key);
            if (item != null)
            {
                items.Remove(item);
            }
            return;
        }


        public void RemoveExpired()
        {
            foreach (var item in items)
            {

                if (item.Expiration <= DateTime.Now)
                {
                    items.Remove(item);

                }
            }
            return;
        }

    }
}
