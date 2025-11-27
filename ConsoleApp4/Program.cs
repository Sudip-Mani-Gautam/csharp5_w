using System;

class Program
{
    static void Main(string[] args)
    {
        // Nepali Teacher
        NepaliTeacher nepali = new NepaliTeacher("Ram");
        nepali.Teaching();     // overridden method
        nepali.SalaryInfo();   // sealed method

        Console.WriteLine("----------------------------");

        // English Teacher
        EnglishTeacher english = new EnglishTeacher("John");
        english.Teaching();    // uses base class method
        english.SalaryInfo();  // sealed, same for all teachers
    }
}
