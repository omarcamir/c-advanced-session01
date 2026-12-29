namespace assignment_01.GenericClass
{
    internal class Pair<TKey, TValue>
    {

        public TKey FName { get; set; }
        public TValue SName { get; set; }
        public Pair(TKey fName, TValue sName)
        {
            FName = fName;
            SName = sName;
        }

        public override string ToString()
        {
            return $"Full Name: {FName} {SName}";
        }
    }
}
