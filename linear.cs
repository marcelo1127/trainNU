using System.Collections.Generic;
class linear
{
    public static void Linear()
    {
        int[] num = { 10, 20, 30, 40 };
        int procurar = 30;
        bool encontrado = false;
        for (int i = 0; i < num.Length; i++)
        {

            if (num[i] == procurar)
            {
                encontrado = true;
                break;
            }
            
        }
                Console.WriteLine(encontrado ? "sim": "não");
        
    }
}