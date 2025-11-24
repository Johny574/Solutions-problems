// See https://aka.ms/new-console-template for more information


public static class Program
{
    public static void Main(string[] args)
    {
        List<int> arr = new List<int>{3, 3, 2, 1, 3, 3, 3};
        Console.WriteLine(equalizeArray(arr));
    }
    public static int equalizeArray(List<int> arr)
    {
        var i = arr.Count - arr.GroupBy(x => x).OrderByDescending(x => x.Count()).First().Count();
        Console.WriteLine(i);
        return 0;
    }
}
