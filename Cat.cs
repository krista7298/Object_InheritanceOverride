/*******************************************************************
* Name: Krista Agustin
* Date: 07/21/2026
* Assignment SDC220 Performance Assessment - Inheritance & Overriding
*
* Cat class.
* This derived class inherits the Name and Legs properties from
* Animal and adds a Sound property. It overrides the PrintAnimal
* method to display the cat's information.
*/

public class Cat : Animal
{
    public string Sound { get; set; }

    public Cat(string name, int legs, string sound)
        : base(name, legs)
    {
        Sound = sound;
    }

    public override void PrintAnimal()
    {
        Console.WriteLine(
            "The Cat's name is {0}, it has {1} legs and is making a {2} sound.",
            Name,
            Legs,
            Sound);
    }
}
