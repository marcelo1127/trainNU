using System;


class Principe
{
    public static void Senhor()
    {
        Pessoa p1 = new Pessoa();
        p1.nome = "Jesus";
        p1.idade = 2026;
        p1.Falar();

    }
}
class Pessoa
{
    public string nome;
    public int idade;

    public void Falar()
    {
        Console.Write($"{nome} : Olá");
    }

}