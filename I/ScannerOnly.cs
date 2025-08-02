using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISP
{
    public class ScannerOnly : IScannable
    {
        public void Scan()
        {
            Console.WriteLine("Scanning document using ScannerOnly...");
        }
    }
}


