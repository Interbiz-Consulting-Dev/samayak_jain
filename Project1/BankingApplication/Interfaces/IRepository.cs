using System.Collections.Generic;

namespace BankingApplication.Interfaces
{
    //Generic interface for repositories for reusability for multiple datatypes
    internal interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        T GetById(string id);
        List<T> GetAll();
    }
}