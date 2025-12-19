using System;
using System.Data;
using Microsoft.Data.SqlClient;

class Program1
{
    static string connectionString =
        "Server=Aditya;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

    static void Main()
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Students", con);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            DataSet ds = new DataSet();
            adapter.Fill(ds, "Students");

            DataTable table = ds.Tables["Students"];
            table.PrimaryKey = new DataColumn[] { table.Columns["Id"] };

            Console.WriteLine("Before Update:");
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine(
                    $"Id: {row["Id"]}, Name: {row["Name"]}, Age: {row["Age"]}, Grade: {row["Grade"]}"
                );
            }

            table.Rows[0]["Grade"] = "A+";
            adapter.Update(ds, "Students");

            Console.WriteLine("\nAfter Update:");
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine(
                    $"Id: {row["Id"]}, Name: {row["Name"]}, Age: {row["Age"]}, Grade: {row["Grade"]}"
                );
            }
        }
    }
}
