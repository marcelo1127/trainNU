using System.Collections.Generic;
class Borbulhar
{
    public static void Bubble()
    {
        int[] Num = { 11, 1, 3, 7, 12, 23, 19, 10 };
        for (int i = 0; i < Num.Length - 1; i++)
        {
            for (int J = 0; J < Num.Length - 1 - i; J++)
            {
                if (Num[J] > Num[J + 1])
                {
                    int temporario = Num[J];
                    Num[J] = Num[J + 1];
                    Num[J + 1] = temporario;
                }
            }
        }
        foreach (int num in Num)
        {
            Console.WriteLine(num);
        }
    }
}