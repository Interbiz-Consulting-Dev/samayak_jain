using Extensions;
using System;

namespace Extensions
{
    //Extension on premitive data type
    public static class Extended
    {
        public static void TellEven(this int x)
        {
            Console.WriteLine(x%2==0);
        }
    }

    public static class StringExtension
    {
        public static int ReturnCount(this string s)
        {
            if(string.IsNullOrEmpty(s) || string.IsNullOrWhiteSpace(s)) return 0;
            string[] arr = s.Split();
            return arr.Length;
        }
    }

    //Extension on user defined class
    public class Student
    {
        public string Name {  get; set; }
        public int Marks { get; set; }

        public Student(string name, int marks)
        {
            Name = name;
            Marks = marks;
        }

    }

    public static class StudentExtension
    {
        public static void Result(this Student s)
        {
            if (s.Marks > 40) Console.WriteLine($"{s.Name} passed with {s.Marks} marks");
            else Console.WriteLine($"{s.Name} failed with {s.Marks} marks");
        }
    }


    //Extension on interface
    public interface ILogger
    {
        void Log(string message);
    }

    class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Log: \n" + message);
        }
    }

    public static class LoggerExtensions
    {
        public static void LogError(this ILogger logger, string error)
        {
            logger.Log("Error: " + error);
        }
    }
}


//int x = 5;
//x.TellEven();
//4.TellEven();

//string msg = "My name is Samyak Jain";
//Console.WriteLine(msg.ReturnCount());

//Student s1 = new Student("Sam", 60);
//Student s2 = new Student("ABC", 30);
//s1.Result();
//s2.Result();

//ILogger logger = new ConsoleLogger();
//logger.LogError("File not found");