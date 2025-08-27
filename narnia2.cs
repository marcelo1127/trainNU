using System.Collections.Generic;
using System.Runtime.InteropServices;
class Narnia2
{
    public static void N()
    {
        gatin GAAAAtiiin = new gatin();
        GAAAAtiiin.FingirNãoFalar();
        GAAAAtiiin.nome = "Caça bobos";
        string name = "Caça bobo";
        int i = 3;
        GAAAAtiiin.Comer(name, i);
        Console.WriteLine($"{name} parou de fingir porque está só entre amigos , um humano aliás ");
        GAAAAtiiin.Falar();
    }
}
class Animal2 : RaçaYumi
{
    public virtual void FingirNãoFalar() => Console.WriteLine("som genérico");
    public virtual void Comer(string s) => Console.Write("O animal quer ração");
}
class gatin : Animal2
{
    public override void FingirNãoFalar() => Console.WriteLine("MIAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAU!");
    public virtual void Comer(string s, int quantidade) => Console.WriteLine($"O {s} quer ração , coloque {quantidade} potes para ele");
    public override void Falar() => Console.WriteLine($"{nome} : humano fale direito , eu em sei falar melhor que você");
}
