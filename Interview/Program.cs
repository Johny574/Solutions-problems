
public static class Program
{
    public static void Main(string[] args)
    {
        var str1 = "aabbb";
        var str2 = "aabb";


        var l = getRemovableIndices(str1, str2);
        for (int i = 0; i < l.Count; i++)
        {
            Console.WriteLine(l[i]);   
        }
    }

    public static List<int> getRemovableIndices(string str1, string str2)
    {
        List<int> result = new();
        
        if (str1.Length != str2.Length + 1)
            return new List<int>() { -1 };

        string temp;
        for (int i = 0; i < str1.Length; i++)
        {
            temp = str1.Remove(i, 1);

            if (temp.Equals(str2))
            {
                result.Add(i);
            }
        }

        if (result.Count.Equals(0))
            return new List<int>() { -1 };

        return result;
    }
}
