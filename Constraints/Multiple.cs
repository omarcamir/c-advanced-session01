using assignment_01.GenericInterface;

namespace assignment_01.Constraints
{
    internal class Multiple<T> where T : Teacher<T>, IRepository<T>, new()
    {
    }
}
