using System;

namespace HW_14;

class Dog:Animal
{
    public override void Eat()
    {
        Console.WriteLine(Name);
        Console.WriteLine("Eating");
    }
}
