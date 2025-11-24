public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(taumBday(3,5,3,4,1));
    }

    public static long taumBday(int b, int w, int bc, int wc, int z)
    {
        long wcost = wc < bc + z ? wc : bc + z;
        long bcost = bc < wc + z ? bc : wc + z;
        return b * bcost + w * wcost;
    }
}
