using System;
using System.IO;

namespace task8
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string directoryPath1 = "C:\\test1";
            string directoryPath2 = "C:\\test2";


            if (!Directory.Exists(directoryPath1))
            {
                Directory.CreateDirectory(directoryPath1);
            }
            if (!Directory.Exists(directoryPath2))
            {
                Directory.CreateDirectory(directoryPath2);
            }

            string filepath1 = Path.Combine(directoryPath1, "test1.txt");
            string filepath2 = Path.Combine(directoryPath2, "test2.txt");

            string content = "This is from test1";
            File.WriteAllText(filepath1, content);
            Console.WriteLine("Sucessfully written to file 1");

            if (File.Exists(filepath1))
            {
                content = File.ReadAllText(filepath1);
                Console.WriteLine("File Content:");
                Console.WriteLine(content);
            }
            else
            {
                Console.WriteLine("File does not exist");
            }

            Console.WriteLine("Now writing to file2:");
            File.WriteAllText(filepath2, content);


            Console.WriteLine("Now deleting file1");
            if (File.Exists(filepath1))
            {
                File.Delete(filepath1);
                Console.WriteLine("File Deleted sucessfully!");
            }
            else
            {
                Console.WriteLine("File does not exist!");
            }


        }
    }
}
