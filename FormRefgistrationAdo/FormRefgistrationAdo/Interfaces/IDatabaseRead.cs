using FormRefgistrationAdo.Models;
using System.Collections.Generic;

namespace FormRefgistrationAdo.Interfaces
{
    public interface IDatabaseRead
    {
        public List<Customer> Read();
        public Customer Read(int id);
    }
}
