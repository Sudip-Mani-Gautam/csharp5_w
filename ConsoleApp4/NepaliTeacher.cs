using System;

public class NepaliTeacher : Teacher
{
    public NepaliTeacher(string name) : base(name)
    {
    }

    // Overriding Teaching() method
    public override void Teaching()
    {
        Console.WriteLine($"{Name}: Teacher teaches in Nepali");
    }
}
