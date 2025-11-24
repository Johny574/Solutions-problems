public static class Program
{
    public static void Main(string[] args)
    {
        int n = 4;
        List<int >width = new List<int>(){2,3,2,1};
        List<List<int>> cases = new List<List<int>>(){ new(){1,2}, new(){2,4} };
        foreach (var item in serviceLane(n,width,cases))
        {
            Console.WriteLine(item);   
        }  
    }

    public static List<int> serviceLane(int n, List<int> width, List<List<int>> cases)
    {
        List<int> result = new List<int>(cases.Count);
        
        for (int i = 0; i < cases.Count; i++)
        {
            var start = cases[i][0];
            var end = cases[i][1] + 1;

            if (end > width.Count)
                end = width.Count;

            var range = width[start..end];
            result.Add(range.Min());
        }


        return result;
    }
}
