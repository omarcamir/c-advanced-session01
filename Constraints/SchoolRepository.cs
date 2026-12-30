using assignment_01.GenericInterface;

namespace assignment_01.Constraints
{
    internal class SchoolRepository<T> where T : IRepository<T>
    {
    }
}
