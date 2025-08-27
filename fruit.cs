using System;
class Fruit
{
    public static void fruit()
    {
        string[] frutas = { "maçã", "banana", "laranja" };

foreach (string fruta in frutas)
{
    if (fruta == "maçã")
    {
        Console.WriteLine(fruta);
    }
}
    }
}