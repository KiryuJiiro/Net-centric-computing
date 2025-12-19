using System;
using System.Collections.Generic;
using System.Text;

namespace Labwork2
{
    public partial class Bird
    {
        public Bird()
        {
            legs = 2;
        }

        public void Count()
        {
            Console.WriteLine($"Bird has {legs} legs");
        }
    }

}
