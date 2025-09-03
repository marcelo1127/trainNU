using System.Collections.Generic;
using System.Security.Cryptography;
class PrD
{
    public static void MD()
    {
        List<Inotificador> n = new List<Inotificador>()
        {
            new SMS(),
            new email()
        };
        Sistema s = new Sistema(n);
        s.Executar();
    }
}

interface Inotificador
{
    void notificar(string s);
}
class email : Inotificador
{
    public void notificar(string s) => Console.WriteLine($"Email: {s}");
}
class SMS : Inotificador
{
    public void notificar(string s) => Console.WriteLine($"SMS: {s}");
}

class Sistema
{
    private List<Inotificador> _notifacador;
    public Sistema(List<Inotificador> notifacador) => _notifacador = notifacador;

    public void Executar()
    {
        Console.WriteLine("Sistema executando...");
        foreach (var n in _notifacador) { n.notificar("Tarefa feita"); } 
    }

}