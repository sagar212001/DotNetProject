using System;

namespace Session1{

class Car{
    string brand, color;
    int Modal = 123 , Price;
    private string name;

    public Car(){
        Console.WriteLine("I am Constructor");
        AcceptDetails();
    }

    public void AcceptDetails(){
        Console.WriteLine("Enter brand Name : ");
        brand = Console.ReadLine();
        Console.WriteLine("Enter color : ");
        color = Console.ReadLine();
        Modal = int.Parse(Console.ReadLine());
        Price = int.Parse(Console.ReadLine());
    }

    public void DisplayDetails(){
        Console.WriteLine("Brand Name {0} {1} {2}", brand, Modal, Price );
    }
}


class Program
{
    static void Main()
    {
        Console.WriteLine("Hello from Codespaces!");
        Car Ford = new Car();
        // Ford.AcceptDetails();
        // Ford.DisplayDetails();
        //Console.WriteLine("Abc {0}", Ford.Modal);
    }
}
}
