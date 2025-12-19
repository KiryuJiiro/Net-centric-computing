using FormRefgistrationAdo.Interfaces;
using System.Data.SqlClient;
namespace FormRefgistrationAdo.Services
{
    public class DatabaseDelete:IDatabasesDelete
    {
        public void Delete(int id)
        {
            string connectionString = "Server=Aditya;Database=CustomerDatabase;Integrated Security=True;";

            string deleteQuery = "DELETE FROM Customer WHERE Id = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
