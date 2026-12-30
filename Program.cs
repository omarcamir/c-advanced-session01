namespace assignment_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Q1: What is a generic class? Why use generics?");
            //Q1: What is a generic class? Why use generics?

            //Answer: Generic class is a class helps us to specify the actual type when we create an object
            // We use it because it's reusable, cleaner code, better performance, and type safe
            //===================================================================================


            // Q3:What are multiple type parameters? Write Pair<TKey,TValue >.

            //Answer:
            //Multiple Type Parameters are used in the generic class which can have more than one parameter 
            //
            //===================================================================================

            // Q4: What is a generic method? Write Swap<T> method.

            //Answer
            // it's a reusable method which can be generic even its class is not generic
            //
            //===================================================================================

            // Q6: What is a generic interface? Write IRepository<T>.

            //Answer
            // a reusable interface its types must be specified by the class which implement it 
            //
            //===================================================================================

            // Q7: What is the 'struct' constraint? Write an example.

            //Answer
            // struct constraint only allows Type (T) to be struct 
            // example in Constraints/MaxValue
            //===================================================================================

            // Q8: What is the 'class' constraint? Write an example.

            //Answer
            // class constraint only allows Type (T) to be class 
            //example in Constraints/Teacher
            //===================================================================================

            // Q9: What is the 'new()' constraint? Write an example.

            //Answer
            // new() Constraint only allows Type (T) which has a parameterless constructor
            //example in Constraints/Student
            //===================================================================================

            // // Q10: What is the interface constraint? Write an example.

            //Answer
            //Interface constraint allows only Type T which implements a specific interface.
            //example in Constraints/SchoolRepository
            //===================================================================================

            // Q11: What is the base class constraint? Write an example.

            //Answer
            //base class constraint allows only Type T inherits base class or the base class itself
            // example in Constraints/SeniorTeacher
            //===================================================================================

            // Q12: How do you apply multiple constraints? Write an example.

            //Answer
            // by this arrangement: 
            // 1- Primary Constraint
            // 2- Secondary Constraint
            // 3- parameterless constraint
            // example in Constraints/Multiple
            //===================================================================================

            // Q13: What does the 'default' keyword do in generics?

            //Answer
            // the default keyword returns default type based on the actual used type
            //
            //===================================================================================

            // Q15: What is covariance? Explain the 'out' keyword.

            //Answer
            // Covariance allows child type to be used instead of Parent type using out (which means output to get data)
            //
            //===================================================================================

            // Q16: What is contravariance? Explain the 'in' keyword.

            //Answer
            // Contravariance allows Parent type to be used instead of child type using in (which means input to add data)
            //
            //===================================================================================

            // Q17: What is the difference between covariance and contravariance ?

            //Answer
            // Covariance (out): Child to parent
            // Contravariance (in): Parent to Child
            //===================================================================================

            // Q18: How do static members work in generic types?

            //Answer
            // Static members are shared between all instances of the same generic type.
            // Each different type argument has its own static members
            //===================================================================================

            // Q19: How can you inherit from a generic class?

            //Answer
            // A class can inherit from a generic class by using a generic type parameter or a specific type
            // class StudentRepository<T> : Repository<T> {}
            // class StudentRepository : Repository<Student> {}
            //===================================================================================

            // 

            //Answer
            //
            //
            //===================================================================================

            // 

            //Answer
            //
            //
            //===================================================================================

            // 

            //Answer
            //
            //
            //===================================================================================



        }
    }
}
