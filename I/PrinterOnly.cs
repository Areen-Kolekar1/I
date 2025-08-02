using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ISP
{
    public class PrinterOnly : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing document from PrinterOnly...");
        }
    }
}
