using EFwAdo.Data;
using EFwAdo.Interfaces;
using EFwAdo.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace EFwAdo.Services
{
    public class DbService : IDbService
    {
        private readonly string _connectionString;
        private readonly ApplicationDbContext _context;

        public DbService(IConfiguration configuration, ApplicationDbContext context)
        {
            _connectionString = configuration.GetConnectionString("ApplicationDbContext");
            _context = context;
        }
        public List<Employee> GetAllEmployees()
        {
            var employees = new List<Employee>();

            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Address, Email, Password FROM Employee";
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(new Employee
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Address = reader.GetString(2),
                                Email = reader.GetString(3),
                                Password = reader.GetString(4)
                            });
                        }
                    }
                }
            }

            return employees;
        }

        public Employee GetEmployeeById(int id)
        {
            Employee employee = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Address, Email, Password FROM Employee WHERE Id = @Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            employee = new Employee
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Address = reader.GetString(2),
                                Email = reader.GetString(3),
                                Password = reader.GetString(4),                   
                            };
                        }
                    }
                }
            }

            return employee;
        }

        public async Task AddEmployee(Employee employee)
        {
            _context.Add(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEmployee(Employee employee)
        {
            _context.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmployee(int id)
        {
            var employee = await _context.Employee.FindAsync(id);
            if (employee != null)
            {
                _context.Employee.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }
    }
}
