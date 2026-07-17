//using Extensions;
//using System;
//using System.Collections.Generic;

//namespace Demo_Project
//{
//    internal class Program
//    {
//        public static void Main(string[] args)
//        {
//            UserRegistration registration = new UserRegistration();

//            try
//            {
//                registration.RegisterUser(15);
//            }
//            catch (InvalidAgeException ex)
//            {
//                Console.WriteLine($"Registration Error: {ex.Message}");
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Unexpected error: {ex.Message}");
//            }

//            int a = 10, b = 0;
//            try
//            {
//                double res = a / b;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine("Error: " + ex.Message);
//            }
//            finally
//            {
//                Console.WriteLine("Finally block executed");
//            }
//        }
//    }
//}

////        public static IEnumerable<int> GetNumbers(int start, int end)
////        {
////            for (int i = start; i <= end; i++)
////            {
////                Console.WriteLine($"Yielding: {i}");
////                yield return i;
////            }
////        }
////        static void Main(string[] args)
////        {
////            IEnumerable<int> numberSequence = GetNumbers(1, 3);
////            // The code runs line-by-line as the foreach loop requests items
////            foreach (int number in numberSequence)
////            {
////                Console.WriteLine($"Consumed: {number}");
////            }
////        }