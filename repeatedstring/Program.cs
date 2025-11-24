public static class Program
{
    public static void Main(string[] args)
    {
        string s = "abcac";
        int n = 10;

        Console.WriteLine(repeatedString(s, n));
    }

    public static long repeatedString(string s, long n)
    {
        // int index = 0;
        // int count = 0;
        // while(n > 0)
        // {
        //     if (s[index] == 'a')
        //         count++;

        //     index = (index + 1) % s.Count();
        //     n--;
        // }
        // return count;


        long repeats = n / s.Count();
        int remainder = (int)(n % s.Count());

        int fullACount = s.Count(c => c == 'a');
        int remainderACount = s.Substring(0, remainder).Count(c => c == 'a');

        return repeats * fullACount + remainderACount;
    }

}
