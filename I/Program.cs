using System;

namespace ISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create objects
            PrinterOnly printer = new PrinterOnly();
            ScannerOnly scanner = new ScannerOnly();
            AllInOnePrinter allInOne = new AllInOnePrinter();

            // Use them
            printer.Print();           // Only prints
            scanner.Scan();           // Only scans
            allInOne.Print();         // Prints and...
            allInOne.Scan();          // ...Scans too
        }
    }
}
