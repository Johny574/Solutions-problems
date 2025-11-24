
public static class Program
{
    static int[] arr1 = [0, 3, 4, 31];
    static int[] arr2 = [4, 6, 28, 30, 35];
    
    public static void Main(string[] args)
    {
        var result = MergeSorted(arr1, arr2);
        Console.WriteLine(result);
    }

    public static List<int> MergeSorted(int[] arr1, int[] arr2)
    {
        List<int> result = new List<int>();
        int c1 = 0;
        int c2 = 0;

        while (c1 <= arr1.Length -1 || c2 <= arr2.Length -1) // 0(n)
        {
            if (c1 < arr1.Length && arr1[c1] < arr2[c2])
            {
                result.Add(arr1[c1]);
                c1++;
            }
            else
            {
                result.Add(arr2[c2]);
                c2++;
            }
        }
        return result;
    }
}