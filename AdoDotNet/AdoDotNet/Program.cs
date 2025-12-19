using System;
//ADO.NET (ActiveX Data Objects .NET) is a set of classes in
//.NET used to interact with databases. It allows you to connect to
//databases, execute queries, and manage data in your applications.

//How to Use ADO.NET
//Connect: Establish a connection to a database.
//Execute: Run queries or commands.
//Read: Retrieve and process the results.
//Close: Clean up resources.
//Basic Steps
//Create a Connection: Use SqlConnection(for SQL Server) with your database details.
//Execute a Command: Use SqlCommand to run SQL queries.
//Read Results: Use SqlDataReader to read the data returned by your query.
//Close: Close the connection when done.

//Advantages of ADO.NET
//Disconnected Architecture: Works with data offline. You can 
//    fetch data, work with it, and then update the database when ready.
//Strongly Typed Data: Uses DataTables and DataSets to handle data in a structured way.
//Performance: Efficiently handles data with low overhead.
//Scalability: Supports large amounts of data and complex queries.
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=Aditya;Database=dotnet;" +
            "Integrated Security=True;";
        string selectQuery = "SELECT  * FROM Person where salary >=10000";
        string insertQuery = "INSERT INTO Person(Name ,Salary) VALUES('Sita',50000)";
        string updateQuery = "UPDATE Person set Salary =100000 where id =2;";
        string deleteQuery = "DELETE from Person where name ='ram';";
        //SqlConnection connection1 = new SqlConnection(connectionString);
        //connection1.Open();
        //Console.WriteLine(connection1.State);
        //connection1.Close();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            Console.WriteLine(connection.State);
            SqlCommand command = new SqlCommand(insertQuery, connection);
            try
            {
                command.ExecuteNonQuery();
                Console.WriteLine("Insert Success");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.GetType());
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
            connection.Close();
        }
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            SqlCommand command = new SqlCommand(updateQuery, connection);
            command.ExecuteScalar();
            Console.WriteLine("Data Updated");
            connection.Close();

        }
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            SqlCommand command = new SqlCommand(deleteQuery, connection);
            command.ExecuteReader();
            Console.WriteLine("Data deleted");
            connection.Close();

        }
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            SqlCommand command = new SqlCommand(selectQuery, connection);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {

                Console.WriteLine($"Id: {reader[0]}"); // Display first column value
                Console.WriteLine($"Name: {reader[1]}"); // Display first column value
                Console.WriteLine($"Salary: {reader[2]}");
            }
            connection.Close();

        }


    }

}