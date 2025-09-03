using System.Collections.Generic;
class PrI
{
    public static void MI()
    {
        DOCUMENTO D = new DOCUMENTO();
        D.ESCREVER();
        D.LER();
        artigo a = new artigo();
        a.LER();
    }
}
interface ILER { void LER(); }
interface IESCREVER { void ESCREVER(); }
class DOCUMENTO : ILER, IESCREVER
{
    public void LER() => Console.WriteLine("Lendo arquivo");
    public void ESCREVER() => Console.WriteLine("Escrevendo arquivo");
}
class artigo : ILER
{
    public void LER() => Console.Write("Lendo artigo");
}