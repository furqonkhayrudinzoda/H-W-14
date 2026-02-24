using System;

namespace HW_14;

public class Student:Person
{
   public string Study() 
    {
        return $"The  {Name} is studying.";
    }
    public Student(string name) : base(name)
    {}
}
