//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Demo_Project
//{
//    internal class Test
//    {
//        static void Main(string[] args)
//        {
//            ILogger logger = new EnterpriseLogger();
//            logger.Log("System initialization started.");

//            SmartDevice myPhone = new SmartPhone("iPhone 17 Pro", "Apple");

//            Console.WriteLine($"[Encapsulation]: Model Name: {myPhone.ModelName}");

//            myPhone.PowerOn();
//            myPhone.DisplayDetails();

//            Console.WriteLine($"[Overloading 2 values]: {myPhone.Calculate(10, 20)}");
//            Console.WriteLine($"[Overloading 3 values]: {myPhone.Calculate(10, 20, 30)}");

//            Console.WriteLine("\n--- Method Hiding Behavior ---");
//            SmartPhone directPhoneRef = new SmartPhone("Galaxy S26", "Samsung");
//            directPhoneRef.Disconnect();

//            SmartDevice basePhoneRef = directPhoneRef;
//            basePhoneRef.Disconnect();
//        }
//    }

//    public interface ILogger
//    {
//        void Log(string message);
//    }

//    public abstract class SmartDevice
//    {
//        public string ModelName { get; set; }
//        protected string Brand { get; set; }

//        protected SmartDevice(string model, string brand)
//        {
//            ModelName = model;
//            Brand = brand;
//        }

//        public abstract void PowerOn();
//        public virtual void DisplayDetails()
//        {
//            Console.WriteLine($"[Base Device]: {Brand} - {ModelName}");
//        }

//        public int Calculate(int a, int b) => a + b;
//        public int Calculate(int a, int b, int c) => a + b + c;

//        public void Disconnect()
//        {
//            Console.WriteLine("Base Class: Disconnecting smart device safely...");
//        }
//    }

//    public class SmartPhone : SmartDevice
//    {
//        public SmartPhone(string model, string brand) : base(model, brand) { }
//        public override void PowerOn()
//        {
//            Console.WriteLine($"[Smartphone Power]: {ModelName} screen lights up.");
//        }

//        public override void DisplayDetails()
//        {
//            Console.WriteLine($"[Smartphone Override]: Premium hand-held unit by {Brand}.");
//        }

//        public new void Disconnect()
//        {
//            Console.WriteLine("Child Class (New): Instantly severed mobile cellular link.");
//        }
//    }

//    public class EnterpriseLogger : ILogger
//    {
//        public void Log(string message)
//        {
//            Console.WriteLine($"[Logger]: {message}");
//        }
//    }
//}
