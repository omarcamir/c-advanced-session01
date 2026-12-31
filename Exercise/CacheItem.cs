namespace assignment_01.Exercise
{
    internal class CacheItem<TKey, TValue>
    {

        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public DateTime Expiration { get; set; }
        public CacheItem(TKey key, TValue value, TimeSpan expiration)
        {
            Key = key;
            Value = value;
            Expiration = DateTime.Now.Add(expiration);
        }
    }
}
