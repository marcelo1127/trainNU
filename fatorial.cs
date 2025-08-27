using System.Collections.Generic;
class Fatory
{
    public static int Fatorial(int n)
    {
        if (n == 0 || n == 1) return 1;
        return n* Fatorial(n - 1);
                 
        
    }
    
    
}