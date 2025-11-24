



public static class Program
{
    static string str = "abcdefg";

    public static void Main(string[] args)
    {
        Console.WriteLine(reversestring(str));
    }

    public static string reversestring(string str)
    {
        if (str == "" || str == null)
            throw new System.Exception("String can't be null");

        if (str.Length < 2)
            return str;

        char[] result = new char[str.Length];
        int length = str.Length - 1;
        for (int i = length; i >= 0; i--) // 0(n)
        {
            result[length - i] = str[i];
        }
        return string.Join("", str.Reverse());
        // return string.Join("", result);

    }
}