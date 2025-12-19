using EFwAdo.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EFwAdo.Interfaces
{
    public interface IDbService 
    {

        public List<Employee> GetAllEmployees();
        public Employee GetEmployeeById(int id);
        public Task AddEmployee(Employee employee);    
        public Task UpdateEmployee(Employee employee); 
        public Task DeleteEmployee(int id);
    }
}
