namespace assignment_01.GenericInterface
{
    internal interface IRepository<T>
    {
        public void Add(T item);

        public T GetAllItems();
    }
}
