using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Project
{   //Generic Class
    internal class GenericClass<T>
    {
        private List<T> data = new List<T>();
        public void AddToList(T value)
        {
            data.Add(value);
            Console.WriteLine(value + " added");
        }
    }

    //Generic Interface
    public interface IGenericClass<T>
    {
        T AddNumbers(T a, T b);
    }
    //Class Implementing the Interface
    public class EvalNumbers: IGenericClass<int>
    {
        public int AddNumbers(int a, int b)
        {
            return a + b;
        }
    }

    //Generic Class implementing Interface(Constraint)
    public interface IGeneric<T>
    {
        T Len(T a);
    }
    public class EvalNum<T> where T: IGeneric<string>
    {
        public string Len(string a)=> $"{a.Length}";
    }

    public class Calculate : IGeneric<string>
    {
        public string Len(string a)
        {
            return $"{a.Length}";
        }
    }
}
