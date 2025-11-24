public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(squares(17,24));

    }
    // public static int squares(int a, int b)
    // {
    //     int squares = 0;
        
    //     for (int i = a; i < b+1; i++)
    //     {
    //         var sqrt = Math.Sqrt(i);
    //         if (sqrt % 1 == 0)
    //             squares++;
    //     }
    //     return squares;
    // }

    public static int squares(int a, int b)
    {
        var start = (int)Math.Ceiling(Math.Sqrt(a));
        var end = (int)Math.Floor(Math.Sqrt(b));
        var squares = end - start + 1;
        return Math.Max(squares, 0);
    }
}