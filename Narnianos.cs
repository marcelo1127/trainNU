using System.Collections.Generic;
class Animal
{
    public static void TALK()
    {
        RaçaYumi AUAU = new RaçaYumi();
        AUAU.nome = "Yumi";
        AUAU.Uivar();
        AUAU.Falar();
 

    }
}
class Narnianos
{
    public string nome; 
    public virtual void Falar() => Console.Write("fala ai Zé ruela Humano , Aslan me mandou!");

}
class RaçaYumi : Narnianos
{
    public void Uivar() => Console.Write($"{nome} : AUUUUUUU " ); 
    
}