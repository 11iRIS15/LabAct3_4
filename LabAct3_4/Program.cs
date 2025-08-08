using System;

class Activity4
{
    static void Main()
    {
        string[] names = new string[3];

        for (int i = 0; i < names.Length; i++)
        {
            Console.Write($"Enter name #{i + 1}: ");
            names[i] = Console.ReadLine();
        }

        Console.WriteLine("\nName Details:");
        foreach (string name in names)
        {
            char first = name[0];
            char last = name[name.Length - 1];

            Console.WriteLine($"Original: {name}, First: {first}, Last: {last}, UPPERCASE: {name.ToUpper()}");
        }
    }
}
