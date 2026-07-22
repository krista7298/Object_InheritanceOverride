/*******************************************************************
* Name: Krista Agustin
* Date: 07/21/2026
* Assignment SDC220 Performance Assessment - Inheritance & Overriding
*
* Main application class.
* This application demonstrates inheritance and method overriding
* by creating Animal and Cat objects, displaying their properties,
* updating them, and displaying the updated information.
*/

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(
            "\nKrista Agustin - Week 5 PA Inheritance and Overriding\n");

        // Create one Animal and one Cat
        Animal animal = new Animal("Nagini", 0);
        Cat cat = new Cat("Tobi", 4, "purring");

        Console.WriteLine("Original information:");

        animal.PrintAnimal();
        cat.PrintAnimal();

        // Update the Animal
        animal.Name = "Lionel";
        animal.Legs = 4;

        // Update the Cat
        cat.Name = "Wren";
        cat.Legs = 4;
        cat.Sound = "meowing for treats";

        Console.WriteLine("\nUpdated information:");

        animal.PrintAnimal();
        cat.PrintAnimal();
    }
}
