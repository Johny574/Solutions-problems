public static class Program
{
    static string[] arrays = new string[3] { "a", "b", "c" }; // static array
        static List<string> arrays1 = new List<string>()
    { 
        "a",
        "b",
        "c",
        "d",
    };

    public static void Main(string[] args)
    {
        // arrays.Append(); 0(1)
        // arrays.Prepend(); 0(n)
        arrays1.Insert(2, "e"); // 0(n)


    }
}

