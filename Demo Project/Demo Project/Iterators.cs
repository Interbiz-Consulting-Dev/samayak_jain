//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Demo_Project
//{
//    internal class Iterators
//    {
//        public static void Main()
//        {   //Iterator without foreach loop(internal working of foreach loop)
//            IEnumerable<int> numbers = GetNumbers();
//            using (IEnumerator<int> enumerator = numbers.GetEnumerator())
//            {
//                while (enumerator.MoveNext())
//                {
//                    int currentItem = enumerator.Current;
//                    Console.WriteLine(currentItem);
//                }
//            }
//        }
//        static IEnumerable<int> GetNumbers()
//        {
//            yield return 10;
//            yield return 20;
//            yield return 30;
//        }
//    }
//}
