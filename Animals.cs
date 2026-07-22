/*******************************************************************
* Name: Krista Agustin
* Date: 07/21/2026
* Assignment SDC220 Performance Assessment - Inheritance & Overriding
*
* Animal class.
* This is the base class that stores an animal's name and number
* of legs. It also provides a virtual method for printing the
* animal's information.
*/

public class Animal
{
    public string Name { get; set; }

    public int Legs { get; set; }

    public Animal(string name, int legs)
    {
        Name = name;
        Legs = legs;
    }

    public virtual void PrintAnimal()
    {
        Console.WriteLine(
            "The Animal's name is {0} and it has {1} legs.",
            Name,
            Legs);
    }
}