
using _2026_04_16_readonly_exercise;

internal class Program
{
    static void Main()
    {
        Character character = new Character("Arin");

        Console.WriteLine("Character Created");
        Console.WriteLine($"Name: {character.Name}");
        Console.WriteLine($"Health: {character.Health}");
        Console.WriteLine($"ID: {character.Id}");
    }
}