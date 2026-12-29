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

        public void Swap(ref TKey key1, ref TKey key2)
        {
            TKey temp = key1;
            key1 = key2;
            key2 = temp;
        }


    }
}
