using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Xml;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
//senha databank : m05102002J
class Program
{
    static void Main(string[] args)
    {
        //exercícios : 7
        //int respo = Convert.ToInt32(Console.ReadLine().Trim());
        //Second.GO(respo);


        //Firt.SecondBig();


        //string res = Console.ReadLine();
        //chara.charac(res);


        //par.Par();


        //string[] user = Console.ReadLine().Trim().Split(' ' , ' ' ,',' );
        //parc.Parc(user);


        //segundoMaiorNUM.SEgundo();


        //Soma.SOMAR();


        //CHARAC.CC();


        //MN.MMNN();


        //PI.pi();


        //PDM.pdm();


        //SV.sv();


        //FB.fb();


        //NOTE.note();


        //words.Words();


        //converter.Converter();


        //SomarPar.somarpar();


        //NumerosPrimos.numerosprimos();


        //BS.bs();


        //inn.ss();


        //cpf.CPF();


        //nega.Nega();


        //Media.media();


        //inve.Inve();


        //reve.Reve();


        //Dig.dig();


        under.Under();


        
        //exercícios : 7


        /*API REST e JSON : 6
        R#st(procura nos arquivos)
        API REST e JSON : 6 */


        //DataBank : 5
        //BD.Bd();
        //DataBank : 5


        //SOLID : 4
        //PrD.MD();
        //PrI.MI();
        //PrL.ML();
        //PrO.MO();
        //PrS.MS();
        //SOLID : 4


        //POO(classes , heranças , encapsulamento , polimorfismo ,etc) : 3
        //C.Carea();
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
class under
{
    public static void Under()
    {
        Console.WriteLine($"Escreva frases ou uma palavra : ");
        string s = Console.ReadLine();

        string scorrect = s.Replace(" ", "_");

        Console.WriteLine(scorrect);
    }
}
class Dig
{
    public static void dig()
    {
        Console.WriteLine($"Escreva um número");
        int n = Convert.ToInt32(Console.ReadLine());
        string s = n.ToString();
        int c = 0;

        foreach (var item in s)
        {
            if (s.Contains(item))
            {
                c++;
            }

        }
        Console.WriteLine($"Número de digitos do seu número {c}");
    }
}
class reve
{
    public static void Reve()
    {
        int[] nn = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 8, 76, 5, 3, 2, 2, 45, 67, 8, 65, 3, 3, 7, 70 * 7, 10, 12, 7 };

        int[] inv = nn.Reverse().ToArray();

        foreach (int i in inv)
        {
            Console.Write(i);
        }
    }
}
class inve
{
    public static void Inve()
    {
        int[] whatever = { 1, 2, 3, 4, 5, 6, 7, 9, 3, 323, 7, 12, 70 * 7, 10 };


        for (int n = whatever.Length - 1; n >= whatever.Length - whatever.Length; n--)
        {
            Console.WriteLine(whatever[n]);
        }


    }
}
class Media
{
    public static void media()
    {
        double[] me = { 1, 2, 3, 4, 5, 6, 7, 8, 990, 21, 34, 42, 45 };
        double m = 0;
        double div = me.Length;

        foreach (double i in me)
        {
            m += i;
        }
        double result = m / div;
        Console.WriteLine($"Média : {result}");
    }
}
class nega
{
    public static void Nega()
    {
        int[] negat = { -1, 1, 2, -2, 3, -3, 4, -5, 5, -4, 6, -6, 7, -8, -9, -10 };
        int negati = 0;
        foreach (int i in negat)
        {
            if (i < 0)
            {
                negati++;
            }
        }
        Console.WriteLine($"Números negativos : {negati}");
    }

}
class cpf
{
    public static void CPF()
    {
        string c = "777.777.777-77";
        string p = c.Replace(".", "").Replace("-", "");
        if (p.Length == 11 && long.TryParse(p, out long n))
        {
            Console.WriteLine("Válido");
        }
        else Console.WriteLine("Inválido");
    }
}
class inn
{
    public static void ss()
    {
        Console.WriteLine("Escreva uma unica palavra");
        string s = Console.ReadLine();

        string ss = new string(s.Reverse().ToArray());

        Console.WriteLine(ss);

    }
}
class BS
{
    public static void bs()
    {
        int[] bbss = { 1, 6, 8, 3, 88, 334, 884, 789, 12, 10, 7, 70 * 7 };
        for (int i = 0; i < bbss.Length - 1; i++)
        {
            for (int j = 0; j < bbss.Length - 1 - i; j++)
            {
                if (bbss[j] > bbss[j + 1])
                {
                    int tempo = bbss[j];
                    bbss[j] = bbss[j + 1];
                    bbss[j + 1] = tempo;
                }
            }
        }
        foreach (var item in bbss)
        {
            Console.WriteLine($" Ordem Crescente {item}");
        }
    }
}
class NumerosPrimos
{
    public static void numerosprimos()
    {
        int[] cousin = { 1, 2, 3, 4, 5, 6, 7, 8, 999, 12, 3, 5, 10, 22, 23, 33, 70 * 7, 12, 7, 77, 10, 11 };
        foreach (var item in cousin)
        {
            if (PRIMOS(item))
            {
                Console.WriteLine(item);
            }

        }
        static bool PRIMOS(int n)
        {
            if (n <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
    }
}
class SomarPar
{
    public static void somarpar()
    {
        int[] pares = { 1, 23, 4, 5, 6, 7, 8, 91, 10, 9, 10, 22, 23, 440, 334, 44, 55, 70 * 7, 77, 7, 12, 12 };
        int Soma = 0;
        foreach (var item in pares)
        {
            if (item % 2 == 0)
            {
                Soma += item;
            }
        }
        Console.WriteLine(Soma);
    }
}
class converter
{
    public static void Converter()
    {
        Console.WriteLine("Escreva um número : ");
        int N = Convert.ToInt32(Console.ReadLine());
        string NS = N.ToString();
        Console.WriteLine($"Esse foi o número que você escreveu : {NS}");
        int Dobro = int.Parse(NS);
        int RealDobro = Dobro * 2;
        Console.WriteLine($"Esse é o dobro dele : {RealDobro}");

    }
}
class words
{
    public static void Words()
    {


        Console.WriteLine("Escreva uma frase");

        string F = Console.ReadLine();

        F = F.Replace(",", "");

        string[] count = F.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int quantidade = count.Length;
        Console.WriteLine($"tanto de palavras {quantidade}");


    }
}
class NOTE
{
    public static void note()
    {
        double[] nt = { 2.33, 2.55, 7.55, 7.77, 4, 9.8, 4.7, 9.8, 9.8, 7.7 };
        double M = 0;
        double N = 0;
        foreach (double nn in nt)
        {
            if (nn > M && nn > N)
            {
                N = M;
                M = nn;
            }
        }
        Console.WriteLine($"A segunda maior nota è {N}");
    }
}
class FB
{
    public static void fb()
    {
        Console.WriteLine("Escreva um número inteiro !");
        int n = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i <= n; i++)
        {

            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (i % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else Console.WriteLine(i);
        }
    }
}
class SV
{
    public static void sv()
    {
        string s = "bolinha";

        string ss = s.Replace("a", "").Replace("e", "").Replace("i", "").Replace("o", "").Replace("u", "")
        .Replace("A", "").Replace("E", "").Replace("I", "").Replace("O", "").Replace("U", "");
        Console.WriteLine(ss);
    }
}
class PDM
{
    public static void pdm()
    {
        Console.WriteLine("Escreve uma palavra ai zé ruela");
        string ss = Console.ReadLine();
        string ssss = new string(ss.Reverse().ToArray());
        if (ss == ssss)
        {
            Console.WriteLine("é igual");
        }
        else Console.WriteLine("È não");

    }
}
class PI()
{
    public static void pi()
    {
        int[] mar = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 23, 44, 555, 665, 3336, 3366, 2574, 775, 70 * 7 };
        foreach (var item in mar)
        {
            if (item % 2 == 0)
            {
                Console.WriteLine($"{item} è par");
            }
            else if (item % 2 != 0)
            {
                Console.WriteLine($"{item} è ímpar");
            }
        }
    }
}
class MN()
{
    public static void MMNN()
    {
        int[] intt = { 2, 4, 33, 4, -2, 4 - 444, 55, 2, 4, -444, 4455 };
        int N = int.MaxValue;
        int M = int.MinValue;
        foreach (var item in intt)
        {
            if (item > M)
            {
                M = item;
            }
            else if (item < N)
            {
                N = item;
            }
        }
        Console.WriteLine($"O maior número é {M} e o menor número é {N}");


    }
}
class CHARAC
{
    public static void CC()
    {
        Console.WriteLine("Escreve aí uma frase , zé ruela");
        string sss = Console.ReadLine();
        Dictionary<char, int> BB = Contar(sss);
        foreach (var c in BB)
        {
            Console.WriteLine($"O character : {c.Key} aparece {c.Value} vezes");
        }


        static Dictionary<char, int> Contar(string s)
        {
            Dictionary<char, int> B = new Dictionary<char, int>();
            foreach (var item in s)
            {
                if (B.ContainsKey(item))
                {
                    B[item]++;
                }


                else
                    B[item] = 1;
            }
            return B;
        }
    }
}
class Soma()
{
    public static void SOMAR()
    {
        int[] S = { 1, 2, 5, 23, 66, 356, 88, 46, 7 };
        int nn = 0;
        foreach (int n in S)
        {
            nn += n;

        }
        Console.WriteLine(nn);
    }
}
class segundoMaiorNUM()
{
    public static void SEgundo()
    {
        int[] nn = { 1, 2, 3, 4, 66, 44, 677, 75, 6377, 99, 56789, 445, 7675, 5677654, 4664, 66774 };
        int SE = int.MinValue;
        int MA = int.MinValue;
        foreach (int i in nn)
        {
            if (i > MA)
            {
                SE = MA;
                MA = i;
            }
            else if (i < MA && i > SE)
            {
                SE = i;
            }

        }
        Console.WriteLine($"Segundo menor número : {SE}");
    }
}
class BD
{
    public static void Bd()
    {
        string constStr = "server=127.0.01;user=root;password=m05102002J;database=treino;";
        using (var conn = new MySqlConnection(constStr))
        {
            conn.Open();
            //testei para ver se a concexão pegou e depois continuei o Script
            //Console.WriteLine("Conexão bem sucedida");
            using (var cmd = conn.CreateCommand())
            {
                int linhasAfetadas;

                //cmd.CommandText = "INSERT INTO funcionarios(nome , idade , salario) VALUES(@nome,@idade,@salario)";

                //cmd.Parameters.Clear();
                //cmd.Parameters.AddWithValue("@nome", "Julia");
                //cmd.Parameters.AddWithValue("@idade", 22);
                //cmd.Parameters.AddWithValue("@salario", 3500.00);
                //linhasAfetadas = cmd.ExecuteNonQuery();
                //Console.WriteLine($"Create 1 => linhas inseridas : {linhasAfetadas}");


                //cmd.Parameters.Clear();
                //cmd.Parameters.AddWithValue("@nome", "Marcelo");
                //cmd.Parameters.AddWithValue("@idade", 22);
                //cmd.Parameters.AddWithValue("@salario", 3500.00);
                //linhasAfetadas = cmd.ExecuteNonQuery();
                //Console.WriteLine($"Create 1 => linhas inseridas : {linhasAfetadas}");

                //cmd.Parameters.Clear();
                //cmd.Parameters.AddWithValue("@nome", "Nehara");
                //cmd.Parameters.AddWithValue("@idade", 24);
                //cmd.Parameters.AddWithValue("@salario", 4500.00);
                //linhasAfetadas = cmd.ExecuteNonQuery();
                //Console.WriteLine($"Create 2 => linhas inseridas : {linhasAfetadas}");


                //cmd.CommandText = "UPDATE funcionarios SET salario = @novosalario WHERE nome = @nome";
                //cmd.Parameters.Clear();

                //cmd.Parameters.AddWithValue("@novosalario", 4000.00);
                //cmd.Parameters.AddWithValue("@nome", "Marcelo");
                //linhasAfetadas = cmd.ExecuteNonQuery();

                //Console.WriteLine($"Linhas modifcadas => {linhasAfetadas}");



                //Feito por que era o id número 3 (id = 3) Já que a linha com nome = Julia foi pagada 
                //cmd.CommandText = "UPDATE funcionarios SET id = @id WHERE nome = @nome";
                //cmd.Parameters.Clear();
                //cmd.Parameters.AddWithValue("@id", 2);
                //cmd.Parameters.AddWithValue("@nome","Nehara");
                //linhasAfetadas =cmd.ExecuteNonQuery();


                //cmd.CommandText = "DELETE FROM funcionarios WHERE nome = @nome";
                //cmd.Parameters.Clear();
                //cmd.Parameters.AddWithValue("@nome", "Julia");
                //linhasAfetadas = cmd.ExecuteNonQuery();
                //Console.WriteLine($"Linhas deletadas => {linhasAfetadas}");

                cmd.CommandText = "SELECT * FROM funcionarios";
                cmd.Parameters.Clear();

                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine($"READ => lista de funcionarios :");
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID : {reader.GetInt32("id")} , Nome : {reader.GetString("nome")} , Idade : {reader.GetInt32("idade")} , Salário : {reader.GetInt32("salario")}");
                    }
                }
            }
        }
    }
}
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

