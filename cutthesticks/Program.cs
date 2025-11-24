
public static class Program
{
    public static void Main(string[] args)
    {
        List<int> sticks = new List<int>() {1,2,3};
        foreach (var item in cutTheSticks(sticks))
        {
            Console.WriteLine(item);
        }
    }

    public static List<int> cutTheSticks(List<int> arr)
    {
        List<int> result = new List<int>();

        while (arr.Any(x => x > 0))
        {
            int cut = 0;
            var shortest = arr.Where(x => x > 0).Min();
            for (int i = 0; i < arr.Count; i++)
            {
                if (arr[i] > 0)
                {   
                    arr[i] -= shortest;
                    cut++;
                }
            }
            result.Add(cut);
        }
        return result;
    }
}