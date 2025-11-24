public static class Program
{
    public static void Main(string[] args)
    {
        int n = 12;
        int c = 4;
        int m = 4;
        Console.WriteLine(chocolateFeast(n,c,m));
    }

    public static int chocolateFeast(int n, int c, int m)
    {
        int totalbars = n / c;
        int wrappers = totalbars;
    
        while (wrappers >= m)
        {
            int newbars = wrappers / m;
            totalbars += newbars;
            wrappers -= newbars * m;
            wrappers += newbars;
        }

        return totalbars; 
    }
}