using System.Collections.Generic;

public class PrO
{
    public static void MO()
    {
        descontonatal D = new descontonatal();
        Console.WriteLine($"Desconto natal : {D.calculardesconto(3500)}");

        descontoanonovo d = new descontoanonovo();
        Console.WriteLine($"Desconto ano novo : {d.calculardesconto(3500)}");
    }
}
abstract class Desconto
{
    public abstract double calculardesconto(double valor);
}
class descontonatal : Desconto
{
    public override double calculardesconto(double valor) => valor * 0.1;
}
class descontoanonovo : Desconto
{
    public override double calculardesconto(double valor) => valor * 0.15;
}