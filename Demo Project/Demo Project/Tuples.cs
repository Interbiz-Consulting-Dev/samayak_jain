//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.Cache;
//using System.Text;
//using System.Threading.Tasks;

//namespace Demo_Project
//{
//    internal class Tuples
//    {
//        //Return type of a method
//        public static (int Min, int Max) FindMinMax(int[] numbers)//May omit writing Min and Max in the return type
//        {
//            int min = int.MaxValue;
//            int max = int.MinValue;
//            foreach (int number in numbers)
//            {
//                if (number < min) min = number;
//                if (number > max) max = number;
//            }
//            return (min, max);
//        }

//        public static void Main(string[] args)
//        {
//            //Unnamed Tuple
//            (string, int) me = ("Samyak", 1);
//            Console.WriteLine(me);
//            Console.WriteLine(me.Item1);
//            Console.WriteLine(me.Item2);

//            //Named Tuple
//            (string Name, int Id) i = ("Samyak", 1);
//            Console.WriteLine(i);
//            Console.WriteLine(i.Name);
//            Console.WriteLine(i.Id);

//            //Another declaraation
//            var person = (Name: "Samyak", Age: 20, isStudying: true);
//            Console.WriteLine(person);
//            Console.WriteLine(person.Name);
//            Console.WriteLine(person.Age);
//            Console.WriteLine(person.isStudying);
//            (string Name, int Age, bool isStudying) person1 = (Name: "Samyak", Age: 20, isStudying: true);
//            Console.WriteLine(person);
//            Console.WriteLine(person1.Name);
//            Console.WriteLine(person1.Age);
//            Console.WriteLine(person1.isStudying);

//            //Declaration using Tuple class
//            Tuple<int, Tuple<string, int>> t = new Tuple<int, Tuple<string, int>>(1, Tuple.Create("Samyak", 90));
//            Console.WriteLine(t);
//            Console.WriteLine(t.Item1);
//            Console.WriteLine(t.Item2);
//            Console.WriteLine(t.Item2.Item1);
//            Console.WriteLine(t.Item2.Item2);

//            //Method calling
//            int[] num = new int[] { 1, 2, 3, 4, 5 };
//            var res = FindMinMax(num);
//            Console.WriteLine(res);
//            Console.WriteLine(res.Min);
//            Console.WriteLine(res.Max);

//            //Tuples as input parameters
//            Action<(int, int)> a = tuple => Console.WriteLine($"{tuple.Item1} + {tuple.Item2} is: {tuple.Item1 + tuple.Item2}");
//            a((2, 3));

//            Nullable<(int , string)> person5 = null;
//            person5 = (1, "Name");
//            Console.WriteLine(person5);
//        }

//    }
//}