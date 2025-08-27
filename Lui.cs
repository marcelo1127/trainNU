using System.Collections.Generic;

class Lui
{
    public static void J()
    {
        Dictionary<string, int> idade = new Dictionary<string, int>();
        idade["Jesus"] = 2028;
        idade["Marcelo"] = 22;
        idade["Lei"] = 25;

        Console.WriteLine(idade["Jesus"]);
    }
}