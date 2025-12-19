using FormRefgistrationAdo.Interfaces;
using FormRefgistrationAdo.Models;
using System;
using System.Data.SqlClient;

namespace FormRefgistrationAdo.Services
{
    public class DatabaseRegister:IDatabaseRegister
    {
        public void Register(Customer customer)
        {
            string connectionString = "Server=Aditya;Database=CustomerDatabase;" +
            "Integrated Security=True;";

            string insertQuery = @"
        INSERT INTO Customer
        (Name, Email, Age, Number, Password, Repassword)
        VALUES 
        (@Name, @Email, @Age, @Number, @Password, @Repassword)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    // Add parameters safely
                    command.Parameters.AddWithValue("@Name", customer.Name);
                    command.Parameters.AddWithValue("@Email", customer.Email);
                    command.Parameters.AddWithValue("@Age", customer.Age);
                    command.Parameters.AddWithValue("@Number", customer.Number);
                    command.Parameters.AddWithValue("@Password", customer.Password);
                    command.Parameters.AddWithValue("@Repassword", customer.Repassword);
                    command.ExecuteNonQuery();
                    Console.WriteLine("Insert Success");
                }
            }
        }
    }
}
