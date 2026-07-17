//using System;
//using System.CodeDom;
//using System.Collections;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Demo_Project
//{
//    internal class NonGenericCollections
//    {
//        public static void Main(string[] args)
//        {
//            SortedList sl = new SortedList();
//            sl.Add(1, "Hello");
//            sl.Add(2, 3);
//            sl.Add(3, null);
//            foreach (DictionaryEntry de in sl) Console.WriteLine(de.Key);
//            Queue q = new Queue();
//            q.Enqueue(1);
//            q.Enqueue(2);
//            while (q.Count > 0)
//            {
//                Console.WriteLine(q.Dequeue());
//            }
//        }
//    }
//}


////ArrayList arr = new ArrayList();
////arr.Add(0);
////arr.Add(1);
////arr.Add(4);
////arr.Add("Samyak");
////arr.Add(true);
////arr.Add(null);
////arr.Add(15.25);
////int[] a = new int[] { 2, 3, 4 };
////arr.AddRange(a);
////arr.AddRange(new[] {5, 6, 7, 8, 9 ,10});
////arr.RemoveRange(5, 4);
////foreach (var item in arr) Console.Write($"{item}\t");
////Console.WriteLine(arr.BinarySearch(5));
////object[] toArray = arr.ToArray();
////foreach(var item in toArray) Console.Write(item);
////Console.WriteLine();
////Console.WriteLine("Array count and capacity before:");
////Console.WriteLine(arr.Count);
////Console.WriteLine(arr.Capacity);
////arr.TrimToSize();
////Console.WriteLine("Array count and capacity after:");
////Console.WriteLine(arr.Count);
////Console.WriteLine(arr.Capacity);


////Hashtable h1 = new Hashtable();
////h1.Add("1", "Welcome");
////h1.Add("2", "to");
////h1.Add("3", null);
//////h1.Clear();
////Console.WriteLine(h1.ContainsValue("to"));
////foreach(DictionaryEntry de in h1)
////{
////    Console.WriteLine($"{de.Key} | {de.Value}");
////}
////object[] arr = new object[] { 4, 5, 6 };
////h1.CopyTo(arr, 0);
////foreach (DictionaryEntry de in arr) Console.WriteLine(de.Key);

////Stack s = new Stack();
////s.Push(1);
////s.Push(2);
////s.Push(null);
//////Console.WriteLine(s.Count);
////while (s.Count > 0)
////{
////    Console.WriteLine(s.Pop());
////}
