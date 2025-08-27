using System.Collections.Generic;

class Big
{
    public static void Maior()
    {
        int[] numeros = { 1, 2, 3, 4 ,5 ,6 ,7, 8, 9,10};
        foreach (int numero in numeros)
        {
            if (numero % 2 == 0)
            {
                Console.Write($"  {numero}  " );
            }
        }
    }
}