using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Project
{
    internal class Task
    {
        public static int AddNum(int a, int b, int c = 10, string d = "sum")
        {
            if (d == "sum") return a + b + c;
            else return a + b - c;
        }
    }
}

//DateTime Time
//DateTime now = DateTime.Now;
//Console.WriteLine(now.Year);
//Console.WriteLine(now.Minute);
//Console.WriteLine(now.Day);
//Console.WriteLine(now.DayOfYear);
//Console.WriteLine(now.Date);
//Console.WriteLine(now.ToString());
//Console.WriteLine(now.ToString("yyyy-MM-dd"));
//Console.WriteLine(now.ToString("d"));
//Console.WriteLine(now.ToString("D"));
//Console.WriteLine(now.ToString("f"));
//Console.WriteLine(now.ToString("F"));
//Console.WriteLine(now.ToString("t"));
//Console.WriteLine(now.ToString("T"));
//Console.WriteLine(now.ToString("HH"));
//Console.WriteLine(now.ToString("R"));   
//Console.WriteLine(now.ToString("g"));



//public delegate void MyDelegate(string msg);
//public delegate void MyDelegate1(int x, int y);
//public delegate void AnonymousDelegate();
//public static void Print(string msg) => Console.WriteLine($"{msg}");
////public static void Print1(string msg) => Console.WriteLine($"{msg}");
//public static void Print1(int x, int y) => Console.WriteLine($"{x+y}");
//public static void Print2(string msg) => Console.WriteLine($"{msg}");
//public static int Add(params int[] numbers)
//{
//    int sum = 0;
//    foreach (int num in numbers) sum += num;
//    return sum;
//}
//MyDelegate del = Print;
//del += Print1;
//del += Print2;
//del -= Print2;
//del -= Print1;
//del -= Print;
//del("Hello");
//AnonymousDelegate a = () =>
//{
//    Console.Write("Enter your name: ");
//    string s = Console.ReadLine();
//    Console.WriteLine($"Hello, {s}");
//};
//a();
//Delegates
//MyDelegate1 del1 = Print1;
//del1(2, 3);
//int bonus = 10;
//// NON-STATIC: Captures 'bonus'. Allocates a closure object on the heap!
//Func<int, int> normalLambda = x => x + bonus;
//Console.WriteLine(normalLambda(4));
//Action<int, int> a = Print;
//a(2, 3);
//// Takes an integer and checks if it is even
//Predicate<int> isEven = number => number % 2 == 0;
//// Invocation
//Console.WriteLine(isEven(4)); // returns true
//Func<int, int> Square = x => x * x;
//Console.WriteLine(Square(4));


//namespace space1
//{
//    public class Math
//    {
//        public static int Add(int x, int y)
//        {
//            return x+y;
//        }
//    }
//}

//namespace space2
//{
//    public class Math
//    {
//        public static int Add(int x, int y)
//        {
//            return x + y + 10;
//        }
//    }
//}

//public class Animal
//{
//    // Base class provides a default behavior
//    public void MakeSound()
//    {
//        Console.WriteLine("The animal makes a generic sound.");
//    }
//}

//public class Dog : Animal
//{
//    // Derived class changes the behavior
//    public new void MakeSound()
//    {
//        Console.WriteLine("The dog barks!");
//    }
//}

////Animal animal = new Dog();
////Dog dog = new Dog();
////animal.MakeSound();
////((Animal)dog).MakeSound();


//Console.WriteLine("Enter a number: ");
//int num = Convert.ToInt32(Console.ReadLine());
//int[] number = { 1, 2, 3, 4, 5, 6, 7 };
//Console.WriteLine($"Sum of the numbers is: {Add()}");
//Console.WriteLine($"Sum of the numbers is: {space1.Math.Add(2,3)}");
//Console.WriteLine($"Sum of the numbers is: {space2.Math.Add(2, 3)}");
//Console.WriteLine(Task.AddNum(2,3,10,"sub"));
//dynamic x=10;
//x = "100";
//Console.WriteLine(int.TryParse(x, out int s));
//Console.WriteLine(s);
//object obj=null;
//Console.WriteLine(obj==null);

//string s = "HellWorldHello";
//Console.WriteLine(s.Insert(4,"o"));

//bool[] num = new bool[5];
//Console.WriteLine(num[2]);

//int[,] num = new int[3, 2];
//for (int i = 0; i < num.GetLength(0); ++i)
//{
//    for (int j = 0; j < num.GetLength(1); ++j)
//    {
//        Console.Write($"Enter element {i},{j}: ");
//        int x = int.Parse(Console.ReadLine());
//        num[i, j] = x;
//    }
//}

//for (int i = 0; i < num.GetLength(0); ++i)
//{
//    for (int j = 0; j < num.GetLength(1); ++j)
//    {
//        Console.Write($"{num[i, j]} ");
//    }
//    Console.WriteLine();
//}

//Jagged array
//int[][] num = new int[2][];
//num[0] = new int[3];
//num[1] = new int[] { 4, 5 };
//num[0][0] = 1;
//num[0][1] = 2;
//num[0][2] = 3;

//for(int i=0; i<num.Length; ++i)
//{
//    Console.Write("Element " + i + ": ");
//    // inner for loop
//    for (int j = 0; j < num[i].Length; j++)
//    {
//        Console.Write(num[i][j] + " ");
//    }
//    Console.WriteLine();
//}

//int[] num = { 1, 2, 3, 9, 8, 5 };
//Array.Clear(num, 0, 3);
//Console.WriteLine(num[2] + num[3]);

//int[] arr = new int[] {1,2,3,4,5};
//int[] dest = new int[5];
//Array.Copy(arr, 0, dest, 0, 3);
//foreach(int i in dest) Console.WriteLine(i);