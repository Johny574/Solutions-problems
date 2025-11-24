using System.Drawing;

public static class Program
{


    static HashTable<string, string> test;
    public static void Main(string[] args)
    {
        test = new HashTable<string, string>(10);
        test.Set("test1", "a");        
        test.Set("test1", "b");        
        test.Set("test2", "a");

        Console.WriteLine(test.Get("test1"));
        Console.WriteLine(test.Get("test2"));
    }
}


class HashTable<K, V>
{
    List<K> keys;
    List<V> values;

    public HashTable(int size)
    {
        keys = new();
        values = new();
    }

    public V Get(K key)
    {
        if (!keys.Contains(key))
        {
            throw new System.Exception("Key not found"); 
        }

        return values[keys.IndexOf(key)];
    }

    public void Set(K key, V value)
    {
        if (!keys.Contains(key))
        {
            keys.Add(key);
            values.Add(value);
            return;
        }

        values[keys.IndexOf(key)] = value;
    }
}