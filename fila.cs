using System.Collections.Generic;
class Fila
{
    public static void fila()
    {
        Queue<string> fila = new Queue<string>();
        fila.Enqueue("Digory");
        fila.Enqueue("Cor");

        Console.WriteLine(fila.Dequeue());
        Console.WriteLine(fila.Peek());

    }
}