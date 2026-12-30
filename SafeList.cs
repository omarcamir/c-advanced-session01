namespace assignment_01
{
    internal class SafeList<T>
    {
        protected List<T> items = new();
        public void Add(T item) => items.Add(item);
        public int Count => items.Count;
        public T GetValue(int index)
        {
            if (index >= 0 && index < Count)
            {
                return items[index];
            }
            return default;
        }
    }
}
