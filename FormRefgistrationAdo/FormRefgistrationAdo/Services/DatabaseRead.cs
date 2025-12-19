using FormRefgistrationAdo.Interfaces;
using FormRefgistrationAdo.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
namespace FormRefgistrationAdo.Services
{
    public class DatabaseRead : IDatabaseRead
    {
        public List<Customer> Read()
        {
            var customers = new List<Customer>();
            string connectionString = "Server=Aditya;Database=CustomerDatabase;Integrated Security=True;";

            string selectQuery = "SELECT Id, Name, Email, Age, Number FROM Customer";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            customers.Add(new Customer
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Email = reader.GetString(2),
                                Age = reader.GetInt32(3),
                                Number = reader.GetString(4)
                            });
                        }
                    }
                }
            }

            return customers;
        }

        public Customer Read(int id)
        {
            string connectionString = "Server=Aditya;Database=CustomerDatabase;Integrated Security=True;";
            string query = "SELECT * FROM Customer WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) 
                        {
                            return new Customer
                            {
                                Id = (int)reader["Id"],
                                Name = reader["Name"].ToString(),
                                Email = reader["Email"].ToString(),
                                Age = (int)reader["Age"],
                                Number = reader["Number"].ToString(),
                                Password = reader["Password"].ToString(),
                                Repassword = reader["Repassword"].ToString()
                            };
                        }
                        else
                        {
                            return null; 
                        }
                    }
                }
            }
        }
    }
}
