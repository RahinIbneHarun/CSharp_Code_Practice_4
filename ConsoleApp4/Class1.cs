public class Person
{
    // Properties
    public string Name { get; set; }
    public int Age { get; set; }

    // Default constructor (parameterless)
    public Person() { }

    // Parameterized constructor
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    // Method to display info
    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
    }
}