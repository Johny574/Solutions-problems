


public static class Program
{
    public static void Main(string[] args)
    {
        string s = "aba";
        string t = "aba";


        int k = 7;
        Console.WriteLine(appendAndDelete(s,t, k));
    }

    public static string appendAndDelete(string s, string t, int k)
    {
        int c1 = s.Count();
        int c2 = t.Count();
        int min = Math.Min(c1, c2);
        int samecount = 0;

        for (int i = 0; i < min; i++)
        {
            if (s[i] == t[i])
                samecount++;
            else
                break;
        }

        int a = c1 - samecount + (c2 - samecount);

        if (a == k)
            return "Yes";

        if (a < k)
            if ((k-a) % 2 == 0 || k >= c1 + c2)
                return "Yes";

        return "No";
    }

}