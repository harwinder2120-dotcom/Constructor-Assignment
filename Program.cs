using System;

class Program
{
    static void Main(string[] args)
    {
        // -------------------------------------------------------------
        // Create a const variable.
        // Const values cannot be changed after they are assigned.
        // -------------------------------------------------------------
        const string schoolName = "Academy of Learning";

        // -------------------------------------------------------------
        // Create a variable using the keyword 'var'.
        // The compiler automatically determines the data type.
        // -------------------------------------------------------------
        var message = "Welcome to the Constructor Assignment!";

        Console.WriteLine(schoolName);
        Console.WriteLine(message);

        // -------------------------------------------------------------
        // Create an object using the constructor that chains to another.
        // This will call the parameterless constructor first,
        // then the constructor with parameters.
        // -------------------------------------------------------------
        Student student = new Student("Harwinder", 123);

        Console.WriteLine("\nStudent Info:");
        Console.WriteLine("Name: " + student.Name);
        Console.WriteLine("ID: " + student.Id);

        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }
}

// -------------------------------------------------------------
// Student class demonstrating constructor chaining.
// -------------------------------------------------------------
public class Student
{
    // Properties for the student.
    public string Name { get; set; }
    public int Id { get; set; }

    // ---------------------------------------------------------
    // First constructor (parameterless).
    // This runs first when the second constructor is called.
    // ---------------------------------------------------------
    public Student()
    {
        Console.WriteLine("Default constructor called.");
    }

    // ---------------------------------------------------------
    // Second constructor that chains to the first using : this()
    // This allows shared initialization logic.
    // ---------------------------------------------------------
    public Student(string name, int id) : this()
    {
        Name = name;
        Id = id;
        Console.WriteLine("Chained constructor called.");
    }
}
