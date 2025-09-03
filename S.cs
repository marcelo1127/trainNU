using System.Collections.Generic;

class PrS
{
    public static void MS()
    {
        Funcionario f = new Funcionario();
        f.Nome = "Marcelo";
        f.Salariobase = 4000;
        SALVARFUNC ff = new SALVARFUNC();
        ff.Salvar(f);

    }
}
class Funcionario
{
    public string Nome { get; set; }
    public double Salariobase { get; set; }
    protected double Bonificação = 1.25;

    public double salario()
    {
        return Salariobase * Bonificação;
    }
}
class SALVARFUNC
{
    public void Salvar(Funcionario f) =>
         Console.WriteLine($"Salvando funcionário {f.Nome} Salário {f.salario()}" );

    
}