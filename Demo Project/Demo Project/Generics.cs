//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Demo_Project
//{
//    public class Generics
//    {
//        //Generic Method
//        public static void PrintData<T>(T data)
//        {
//            Console.WriteLine(data);
//            Console.WriteLine(data.GetType());
//            Console.WriteLine();
//        }

//        public static void TestData<TKey, TValue>(TKey t1, TValue t2) => Console.WriteLine(t1.GetType() == t2.GetType());
//        public static void Main(string[] args)
//        {
//            PrintData(1);
//            PrintData("Hello");
//            PrintData(true);
//            //object a = null;
//            //PrintData(a);   
//            PrintData(10.2);

//            TestData(1, 3);
//            TestData(1.0, 1.0);
//            TestData("Hello", "Hello");
//            TestData(1, "Hello");
//            TestData(1, 1.0);
//        }
//    }
//}