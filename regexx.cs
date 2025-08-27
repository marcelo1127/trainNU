using System.Text.RegularExpressions;
class regexx
{
    public static void re()
    {
        

string texto = "Ola, mundo!!!";
string resultado = Regex.Replace(texto, "[^a-zA-Z0-9 ]", "");

Console.WriteLine(resultado); // Saída: "Olá mundo"

    }
}