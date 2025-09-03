using System.Collections.Generic;
class PrL
{
    public static void ML()
    {
        List<aanimal> Babys = new List<aanimal>()
        {
            new aanimal(),
            new Dogo(),
            new gatunildo()
        };
        foreach (var puppy in Babys)
        {
            puppy.teste(puppy);
        }
    }

}
class aanimal
{
    public virtual void Sound() => Console.WriteLine("Som genérico");
    public virtual void teste( aanimal a) => a.Sound();
 }
class Dogo : aanimal
{
    public override void Sound() => Console.WriteLine("AUAU");
    public override void teste(aanimal a) => a.Sound();
}
class gatunildo : aanimal
{
    public override void Sound() => Console.WriteLine("Miaaaaaaaaaaaaaaaaaaaaaaaaaau");
    public override void teste(aanimal a) => a.Sound();
}