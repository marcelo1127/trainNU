using System.Collections.Generic;
class ClasseType
{
    public static void Type()
    {
        List<string> types = new List<string>();

        types.Add("Ruvia");
        types.Add("Loira");
        types.Add("Parda");

        Console.WriteLine("tipo : " + types[0]);
        Console.WriteLine("tipos : " + types.Count);
    }
}