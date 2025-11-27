using System;

public class Teacher
{
    public string Name { get; set; }

    public Teacher(string name)
    {
        Name = name;
    }

    // Virtual method to override in child classes
    public virtual void Teaching()
    {
        Console.WriteLine($"{Name}: Teacher teaches in English");
    }

    // Sealed method (cannot be overridden)
    public sealed void SalaryInfo()
    {
        Console.WriteLine($"{Name}: Salary information cannot be overridden");
    }
}
