using System;
class Chamar
{
    public static void chamar()
    {
        bank conta1 = new bank();
        conta1.deposito(750.000);
        //conta1.Saldo(); ou do jeito de passo (funcionaria se fose o método Saldo tambem)
        double money = conta1._saldo();
        Console.WriteLine($"money in bank : {money}");
        
    }
}
class bank
{
    private double saldo;

    public void deposito(double valor)
    {
        saldo += valor;
    }
    public void Saldo()
    {
        Console.Write(saldo);
    }
    // ou o de cima ou o de baixo , são iguais , ams jeitos diferentes de fazer o mesmo resultado
    public double _saldo()
    {
        return saldo;
    }
} 