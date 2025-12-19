using System;
using Microsoft.Data.SqlClient;

class Program
{
    static string connectionString =
        "Server=Aditya;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

    static void Main()
    {
        using (var con = new SqlConnection(connectionString))
        {
            con.Open();

            string insertQuery = @"
                INSERT INTO Students (Name, Age, Grade) VALUES
                ('Zero', 21, 'A'),
                ('Bob', 22, 'B'),
                ('Alice', 20, 'A')";

            SqlCommand insertCmd = new SqlCommand(insertQuery, con);
            insertCmd.ExecuteNonQuery();

            string selectQuery = "SELECT * FROM Students";
            SqlCommand selectCmd = new SqlCommand(selectQuery, con);

            SqlDataReader reader = selectCmd.ExecuteReader();

            Console.WriteLine("Students:");
            while (reader.Read())
            {
                Console.WriteLine(
                    $"Id: {reader["Id"]}, Name: {reader["Name"]}, Age: {reader["Age"]}, Grade: {reader["Grade"]}"
                );
            }

            reader.Close();
        }
    }
}
