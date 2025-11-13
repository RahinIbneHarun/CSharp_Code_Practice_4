using System;

namespace PersonApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Method 1: Using parameterized constructor
            Person person1 = new Person("John Doe", 30);
            person1.DisplayInfo();

            Console.WriteLine(); // Spacing

            // Method 2: Using default constructor + property assignment
            Person person2 = new Person();
            person2.Name = "Jane Smith";
            person2.Age = 25;
            person2.DisplayInfo();

            Console.WriteLine(); // Spacing

            // Method 3: Object initializer syntax
            Person person3 = new Person
            {
                Name = "Mike Johnson",
                Age = 35
            };
            person3.DisplayInfo();

            // Method 4: Using named arguments
            Person person4 = new Person(age: 40, name: "Sarah Williams");
            person4.DisplayInfo();
        }
    }
}