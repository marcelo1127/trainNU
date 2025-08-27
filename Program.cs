using System.Collections.Generic;
using System.Runtime.CompilerServices;
class Program
{
    static void Main(string[] args)
    {
        //exercícios : 4
        //int respo = Convert.ToInt32(Console.ReadLine().Trim());
        //Second.GO(respo);
        //Firt.SecondBig();
        //string res = Console.ReadLine();
        //chara.charac(res);
        //par.Par();
        //string[] user = Console.ReadLine().Trim().Split(' ' , ' ' ,',' );
        //parc.Parc(user);
        //exercícios : 4

        //POO(classes , heranças , encapsulamento , polimorfismo ,etc) : 3
        C.Carea();
        //Narnia2.N();
        //Animal.TALK();
        //Chamar.chamar();
        //Principe.Senhor();
        //POO(classes , heranças , encapsulamento , polimorfismo ,etc) : 3
        //obss : 2
        //UL.Ul();
        //regexx.re();
        //re.P();
        //obss : 2
        //algoritemos basicos e estruturas de dados (if else , dictionary etc): 1
        //Console.WriteLine(Fatory.Fatorial(5));
        //Borbulhar.Bubble();
        //Bi.Binaria();
        //linear.Linear();
        //Big.Maior();
        //Fila.fila();
        //Libro.libro();
        //Lui.J();
        //ClasseType.Type();
        //Fruit.fruit();
        //algoritemos basicos e estruturas de dados (if else , dictionary etc): 1
    }

}
//exercícios
class parc
{
    public static void Parc(string[] s)
    {


        string[] num = s;
        int[] nume = Array.ConvertAll(num, int.Parse);
        
        foreach (var item in nume)
        {
            if (item % 2 == 0)
            {
                Console.Write($"   {item}  ");
            }
            
        }
    }
}
class par
{
    public static void Par()
    {
        int[] pares = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        foreach (var item in pares)
        {
            if (item%2==0)
            {
                Console.Write($"  {item}  ");
            }
        }
    }
}
class chara {
    
    public static void charac(string s)
    {
        
        Dictionary<char, int> qui = ContarChar(s);
        foreach (var item in qui)
        {
            Console.WriteLine($"char : {item.Key} vezes : {item.Value}");
            
        }



        static Dictionary<char, int> ContarChar(string s)
        {
            Dictionary<char, int> contador = new Dictionary<char, int>();
            foreach (var item in s)
            {
                if (contador.ContainsKey(item))
                {
                    contador[item]++;
                }
                else
                contador[item] = 1;
            }

           
            return contador;
        }

    }
}
class Firt
{
    public static void SecondBig()
    {
        int[] segundo = { 10, 2, 33, 4, 55, 66, 111, 44, 587, 345, 985, 457, 0 };

        for (int i = 0; i < segundo.Length - 1; i++)
        {
            for (int j = 0; j < segundo.Length - 1 - i; j++)
            {
                if (segundo[j] > segundo[j + 1])
                {
                    int guarda = segundo[j];
                    segundo[j] = segundo[j + 1];
                    segundo[j + 1] = guarda;
                }
            }
        }
        Console.WriteLine(segundo[segundo.Length-2]);
    }
}
class Second
{
    public static void GO(int n) {
        string FB = "FizzBuzz";
        string F = "Fizz";
        string B = "Buzz";


        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine(FB);
            }
            else if (i % 3 == 0)
                Console.WriteLine(F);
                else if(i %5==0)
                Console.WriteLine(B);
                else Console.WriteLine(i);
    }
    }
    
    
    
}

