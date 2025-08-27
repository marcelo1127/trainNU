using System.Collections.Generic;
class Libro
{
    public static void libro()
    {
        Stack<string> libros = new Stack<string>();
        libros.Push("O cavalo e seu menino");
        libros.Push("O sobrinho do mago");
        Console.WriteLine(libros.Pop());
        Console.WriteLine(libros.Peek());
    }
 }