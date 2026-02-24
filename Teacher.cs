using System;

namespace HW_14;

public class Teacher:Person
{
   public void Explain()
    {
        Console.WriteLine($"The  {Name} is explaining.");
    }
    public Teacher(string name) : base(name)
    {
        
    }
}
