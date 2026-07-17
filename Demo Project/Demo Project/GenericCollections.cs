using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Project
{
    internal class GenericCollections
    {
        //SortedList<Tkey, TValue>
        //public static void Main(string[] args)
        //{
        //    SortedList<int, string> sl = new SortedList<int, string>();
        //    sl.Add(2, "World");
        //    sl.Add(1, "Hello");
        //    sl.Add(4, "Hello");
        //    sl.Add(3, "Hello");
        //    sl.Remove(2);
        //    sl.RemoveAt(2);
        //    foreach (KeyValuePair<int, string> i in sl) Console.WriteLine(i.Key);
        //    foreach(var i in sl) Console.WriteLine(i.Key);
        //    Console.WriteLine(sl.IndexOfKey(1));
        //    Console.WriteLine(sl.IndexOfKey(5));
        //}
    }
}

        //LinkedList<T>
        //public static void Main(string[] args)
        //{
        //    LinkedList<string> ll = new LinkedList<string>();
        //    ll.AddFirst("Hello");
        //    ll.AddLast("World");
        //    LinkedListNode<string> toAdd = ll.First;
        //    ll.AddBefore(toAdd, "...");
        //    ll.AddAfter(ll.Find("World"), "!");
        //    //ll.Remove("...");
        //    //ll.Remove(ll.First);
        //    //ll.RemoveFirst();
        //    //ll.RemoveLast();
        //    foreach (var i in ll) Console.WriteLine(i);
        //    LinkedList<string>.Enumerator em = ll.GetEnumerator();
        //    while (em.MoveNext())
        //    {
        //        var item = em.Current;
        //        Console.WriteLine(item);
        //    }
        //    ((IDisposable)em).Dispose();
        //}

        //Hashset<T>
        //public static void Main(string[] args)
        //{
        //    HashSet<int> h = new HashSet<int>();
        //    h.Add(1);
        //    h.Add(2);
        //    h.Add(2);
        //    h.Add(2);
        //    h.Add(2);
        //    h.Add(2);
        //    h.Add(2);
        //    h.Add(4);
        //    h.Add(5);
        //    h.Add(3);
        //    h.Add(3);
        //    h.Add(3);
        //    h.Add(3);
        //    h.Add(3);
        //    HashSet<int> h1 = new HashSet<int> { 3, 4, 5, 6 };
        //    //h.UnionWith(h1);
        //    h.SymmetricExceptWith
        //        (h1);
        //    Console.WriteLine("Union Result: " + string.Join(", ", h));
        //    //h.Remove(3);
        //    h.RemoveWhere(x => x != 3);
        //    Console.WriteLine(h.Contains(0));
        //    foreach (var i in h) Console.WriteLine(i);//1 2 4 5 3(order is maintained)

        //}

        //Dictionary<TKey, TValue>
        //public static void Main(string[] args)
        //{
        //    Dictionary<int, string> d = new Dictionary<int, string>();
        //    d.Add(1, "A");
        //    d.Add(2, "B");
        //    d.Add(3, "C");
        //    d.Add(4, "D");
        //    if(d.TryGetValue(6, out string val)) Console.WriteLine(val);
        //    foreach (KeyValuePair<int, string> kv in d)
        //    {
        //        Console.WriteLine(kv.Key);
        //    }
        //    Console.WriteLine(d.ContainsValue("B"));
        //    d.Clear();
        //    Console.WriteLine(d.ContainsKey(1));
        //}

        //List<T>
        //public static void Main(string[] args)
        //{
        //    List<int> l = new List<int> { 1, 2, 3, 4, 5 };
        //    //l.Add(int.Parse(Console.ReadLine()));
        //    List<string> li = new List<string> ();
        //    li.Add("Hello");
        //    li.Add(Console.ReadLine());
        //    li.ForEach(x => Console.WriteLine($"{x}..."));
        //    Console.WriteLine(li.Count);
        //    Console.WriteLine(li.Capacity);
        //    li.TrimExcess();
        //    Console.WriteLine(li.Capacity);
        //    bool allSame = li.TrueForAll(m => m == "Hello");
        //    Console.WriteLine(allSame);
        //    li.AddRange(new string[] { "My", "Name", "Is", "Samyak", "Jain" });
        //    foreach (var item in li) Console.WriteLine(item);
        //    l.RemoveAll(x => x % 2 == 0);
        //    l.ForEach(x => Console.WriteLine(x));
        //    int a = l.Find(x => x % 2 == 0);
        //    Console.WriteLine(a);
        //}