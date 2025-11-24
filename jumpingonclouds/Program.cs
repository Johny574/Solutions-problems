
public static class Program
{
    public static void Main(string[] args)
    {
        List<int> c = new List<int>(){0,0,1,0,0,1,0};
        // List<int> c = new List<int>(){0,0,0,0,0,1,0};
        Console.WriteLine(jumpingOnClouds(c));
    }
    public static int jumpingOnClouds(List<int> c)
    {
        int index = 0;
        int count = 0;

        while (index < c.Count - 1)
        {
            if (index + 2 >= c.Count || c[index + 2] == 1)
                index++;
            else
                index += 2;
            count++;
        }
        
        return count;
    }

}