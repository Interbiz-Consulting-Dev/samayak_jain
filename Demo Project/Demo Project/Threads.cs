using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Demo_Project
{
    public class Test
    {
        public void Calculate()
        {
            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(new Random().Next(5));
                Console.Write(" {0},", i);
            }
            Console.WriteLine();
        }
    }

    internal class Threads
    {
        private static Mutex mutex = new Mutex();
        static void MutexDemo()
        {
            try
            {
                mutex.WaitOne();
                Console.WriteLine("{0} has entered in the Domain", Thread.CurrentThread.Name);
                Thread.Sleep(1000);
                Console.WriteLine("{0} is leaving the Domain\r\n", Thread.CurrentThread.Name);
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
        public static void func(object data)
        {
            Console.WriteLine("Func: " + data);
        }
        public static void func1()
        {
            for (int i = 1; i <= 500; ++i) Console.WriteLine("Func1: "+i);
        }

        public static void func2()
        {
            for (int i = 1; i <= 500; ++i) Console.WriteLine("Func2: " + i);
        }
        public static void func3()
        {
            for (int i = 1; i <= 500; ++i) Console.WriteLine("Func3: " + i);
        }
        public static void Main(string[] args)
        {
            Thread t1 = new Thread(func1);
            Thread t2 = new Thread(func2);
            Thread t3 = new Thread(func3);
            t1.Priority = ThreadPriority.Lowest;
            t2.Priority = ThreadPriority.Normal;
            t3.Priority = ThreadPriority.Highest;
            t1.Start();
            t2.Start();
            t3.Start();

            t1.Join();
            t2.Join();
            t3.Join();
            //Thread t3 = Thread.CurrentThread;
            //t3.Name = "Test";
            //Test t = new Test();
            //Thread[] tr = new Thread[5];
            //for (int i = 0; i < 5; i++)
            //{
            //    tr[i] = new Thread(t.Calculate);
            //}
            //foreach (Thread x in tr)
            //{
            //    x.Start();
            //}
            //ThreadPool.QueueUserWorkItem(func);
            //ThreadPool.QueueUserWorkItem(func,123);

            for (int i = 0; i < 4; i++)
            {
                Thread t = new Thread(MutexDemo);
                t.Name = string.Format("Thread {0}:", i + 1);
                t.Start();
            }
        }
    }
}
