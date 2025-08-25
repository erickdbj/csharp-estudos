using System;

namespace sortedset
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            SortedSet<int> a = new SortedSet<int> { 0, 2, 4, 5, 6, 8, 10 };
            SortedSet<int> b = new SortedSet<int> { 5, 6, 7, 8, 9, 10 };

            //PrintCollection(a);

            // union
            SortedSet<int> c = new SortedSet<int>(a);
            c.UnionWith(b); //Une mas sem repetiçao de valores
            PrintCollection(c);

            // intersection
            SortedSet<int> d = new SortedSet<int>(a);
            d.IntersectWith(b); //Os que se repetem
            PrintCollection(d);

            // difference
            SortedSet<int> e = new SortedSet<int>(a);
            e.ExceptWith(b); //Exclue os elementos que tem no B
            PrintCollection(e);
        }

        static void PrintCollection<T>(IEnumerable<T> collection) 
        {
            foreach (T obj in collection)
            {
                Console.Write(obj + " ");
            }
            Console.WriteLine();
        }
    }
}