using System;
class re
{
    public static void P()
    {
        string texto = "Olá, mundo!!!";
string resultado = texto.Replace("!", "").Replace(",", "");

Console.WriteLine(resultado); // Saída: "Olá mundo"
    }
}