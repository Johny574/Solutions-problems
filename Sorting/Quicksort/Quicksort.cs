public static class QuickSortAlgorithm
{
    static int[] input = new int[10]
    {
        90,
        55,
        23,
        67,
        45,
        9,
        1,
        54,
        82,
        61
    };
    public static void Main(string[] args)
    {
        Sort(input, 0, input.Length - 1);
        foreach (var item in input)
        {
            Console.WriteLine(item);
        }
    }

    public static int Partition(int[] arr, int low, int high)
    {
        int pivot = arr[high];

        int i = low - 1;

        for (int j = low; j <= high - 1; j++)
        {
            if (arr[j] < pivot)
            {
                i++;
                Swap(arr, i, j);
            }
        }

        Swap(arr, i + 1, high);
        return i + 1;
    }

    public static void Swap(int[] arr, int i, int j)
    {
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }

    public static void Sort(int[] arr, int low, int high)
    {
        if (low < high)
        {
            int pivot = Partition(arr, low, high);
            Sort(arr, low, pivot - 1);
            Sort(arr, pivot + 1, high);
        }
    }
}