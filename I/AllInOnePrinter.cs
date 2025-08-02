using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISP
{
    public class AllInOnePrinter : IPrintable, IScannable
    {
        public void Print()
        {
            Console.WriteLine("Printing from AllInOnePrinter...");
        }

        public void Scan()
        {
            Console.WriteLine("Scanning from AllInOnePrinter...");
        }
    }
}

