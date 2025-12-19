using System;

namespace TryCatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int result = Divide(10, 0);
                Console.WriteLine($"result of division:{result}");
                int[] a = { 1, 2, 3, 4 };
                Console.WriteLine(a[6]);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Error:Cannot divide by zero.");
            }

            catch (IndexOutOfRangeException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error has occured:{ex.Message}");
                //throw ex
            }
            finally
            {
                Console.WriteLine("Finally block executed");
            }

            static int Divide(int a, int b)
            {
                if (b == 0)
                {
                    throw new DivideByZeroException();
                }
                else
                    return a / b;
            }

        }
    }
}
