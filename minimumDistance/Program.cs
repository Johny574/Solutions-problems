// See https://aka.ms/new-console-template for more information




public static class Program
{
    public static void Main(string[] args)
    {

        List<int> a = new List<int>(){3,2,1,2,3};
        Console.WriteLine(minimumDistances(a));
    }


    public static int minimumDistances(List<int> a)
    {
        int minimumDistance = a.Count;

        for (int i = 0; i < a.Count; i++)
        {
            for (int j = i + 1; j < a.Count; j++)
            {
                if (a[i] == a[j] && j - i < minimumDistance)
                {
                    minimumDistance = j - i;
                }
            }
        }

        if (minimumDistance == a.Count)
            minimumDistance = -1;

        return minimumDistance;
    }
}