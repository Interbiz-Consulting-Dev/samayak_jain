//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Demo_Project
//{
//    public class TestGeneric
//    {

//        public static void Main(string[] args)
//        {
//            GenericClass<int> gc = new GenericClass<int>();
//            gc.AddToList(1);
//            gc.AddToList(2);
//            gc.AddToList(3);

//            GenericClass<string> gcs = new GenericClass<string>();
//            gcs.AddToList("Hello");
//            gcs.AddToList("World");

//            EvalNumbers e = new EvalNumbers();
//            Console.WriteLine(e.AddNumbers(2,3));

//            EvalNum<Calculate> el = new EvalNum<Calculate>();
//            Console.WriteLine(el.Len("Hello"));
//        }
//    }
//}