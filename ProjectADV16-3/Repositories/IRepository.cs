using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectADV16_3.Repositories
{
    public interface IRepository<T>
    {
        void Create(T entity);
        void Update(T entity);
        void Delete(int id);
        T Get(int id);
        IEnumerable<T> GetAll();
    }
}
