using System.Collections.Generic;
class Bi
{
    public static void Binaria()
    {
        int[] Num = { 1,10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
        int procurar = 70;
        int inicio = 0;
        int Fim = Num.Length - 1;
        bool achooo = false;
        while (inicio <= Fim)
        {
            int meio = (inicio + Fim) / 2;
            if (Num[meio] == procurar)
            {
                achooo = true;
                break;
            }
            else if (Num[meio] < procurar)
            {
                inicio = meio + 1;
            }
            else
            {
                Fim = meio - 1;
            }
        }
        Console.WriteLine(achooo ? "Sim" : "Não");

    }
}