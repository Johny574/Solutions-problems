
public static class Program
{
    public static void Main(string[] args)
    {
        kaprekarNumbers(1,99999);
    }
    
    public static void kaprekarNumbers(int p, int q)
    {
        bool kaprekarNumberFound = false;
        string result = "";

        for (int i = p; i <= q; i++) // inclusive
        {
            long sqr = (long)i * i; // use long to avoid overflow
            string sqrstring = sqr.ToString();

            int d = i.ToString().Length;
            string rightStr = sqrstring.Substring(Math.Max(0, sqrstring.Length - d));
            string leftStr = sqrstring.Substring(0, sqrstring.Length - d);

            int left = string.IsNullOrEmpty(leftStr) ? 0 : int.Parse(leftStr);
            int right = string.IsNullOrEmpty(rightStr) ? 0 : int.Parse(rightStr);

            if (left + right == i)
            {
                result += $"{i} ";
                kaprekarNumberFound = true;
            }
        }

        if (!kaprekarNumberFound)
            Console.WriteLine("INVALID RANGE");
        else
            Console.WriteLine(result);
    }

}