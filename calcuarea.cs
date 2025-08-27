using System.Collections.Generic;
class C
{
    public static void Carea()
    {
        List<Forma> Q = new List<Forma> { new quadrado { Lado = 4 }, new circulo { Lado = 7 } };
             foreach (var F in Q)
                {
                        Console.WriteLine(F.CalcularArea());
                }
    }
   
}
public abstract class Forma
{
    public abstract double CalcularArea();
}
 class quadrado : Forma
{
    public double Lado { get; set; }
    public override double CalcularArea() => Lado * Lado;
}
 class circulo : Forma
{
    public double Lado { get; set; }
    public override double CalcularArea() => Lado * Lado;

}