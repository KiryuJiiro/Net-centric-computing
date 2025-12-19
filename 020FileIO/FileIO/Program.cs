using System;
using System.IO;

namespace FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string directoryPath = "C:\\new";
            if(!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            string filePath = Path.Combine(directoryPath, "test.txt");
            string content = "Hello, File I/O in C#!";

            File.WriteAllText(filePath, content);//overwrites the whole file
            Console.WriteLine("File Written Sucessfully");

            if(File.Exists(filePath))
            {
                content = File.ReadAllText(filePath);
                Console.WriteLine("File Content:");
                Console.WriteLine(content);
            }
            else
            {
                Console.WriteLine("File does not exist");
            }

            //appending to a file
            string contenttoadd = "Adding more contents";
            File.AppendAllText(filePath, Environment.NewLine + contenttoadd);
            Console.WriteLine("Content appended sucessfuly");

            using(StreamWriter writer = new StreamWriter(filePath, true))//true indicates use append mode
            {
                writer.WriteLine("Line 1: Hello StreamWriter");
                writer.WriteLine("Line 2: Writing using stream");
            }

            using(StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }

            //deleting a file
            //if (File.Exists(filePath))
            //{
            //    File.Delete(filePath);
            //    Console.WriteLine("File Deleted sucessfully!");
            //}
            //else
            //{
            //    Console.WriteLine("File does not exist!");
            //}
        }
    }
}
