using FormRefgistrationAdo.Interfaces;
using FormRefgistrationAdo.Models;
using System.Data.SqlClient;
namespace FormRefgistrationAdo.Services
{
    public class DatabaseUpdate : IDatabaseUpdate
    {
        public void Update(Customer customer) 
        {
            string connectionString = "Server=Aditya;Database=CustomerDatabase;Integrated Security=True;";
            string updateQuery = @"
        UPDATE Customer
        SET Name = @Name,
            Email = @Email,
            Age = @Age,
            Number = @Number,
            Password = @Password,
            Repassword = @Repassword
        WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", customer.Id);
                    command.Parameters.AddWithValue("@Name", customer.Name);
                    command.Parameters.AddWithValue("@Email", customer.Email);
                    command.Parameters.AddWithValue("@Age", customer.Age);
                    command.Parameters.AddWithValue("@Number", customer.Number);
                    command.Parameters.AddWithValue("@Password", customer.Password);
                    command.Parameters.AddWithValue("@Repassword", customer.Repassword);

                    command.ExecuteNonQuery();
                }
            }
        }    
    }
}
