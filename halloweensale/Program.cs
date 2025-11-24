// See https://aka.ms/new-console-template for more information


using System.Runtime.Intrinsics.Arm;

public static class Program
{
    public static void Main(string[] args)
    {
        int p = 100;
        int d = 1;
        int m = 1;
        int s = 99;

        Console.WriteLine(howManyGames(p,d,m,s));
    }

    public static int howManyGames(int p, int d, int m, int s)
    {
        int count = 0;
        while (s >= p)
        {
            s -= p;
            count++; 
            p = (p - d > m) ? (p - d) : m;

        }
        return count;
    }

}