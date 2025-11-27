using System;

class Program
{
    static void Main(string[] args)
    {
        Printer printer = new Printer();

        // Calling Print(string)
        printer.Print("Hello World!");

        // Calling Print(int)
        printer.Print(123);

        // Calling Print(string, int)
        printer.Print("Repeated Message", 3);
    }
}
