namespace assignment_01.GenericClass
{
    internal abstract class Container<T>
    {
        public abstract void Add(T item);

        public abstract void GetById(int id);
    }
}
