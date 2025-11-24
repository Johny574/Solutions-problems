using System;
using System.Collections.Generic;

public static class Program
{
    public static void Main(string[] args)
    {
        Graph graph = new();
        // Add edges between nodes

        graph.AddEdge("a", "b");
        graph.AddEdge("c", "d");
        graph.AddEdge("d", "e");

        // Run BFS starting from node 1
        List<string> bfsResult = graph.BreadthFirstSearch("e");

        // Print out the result
        Console.WriteLine("BFS Traversal:");
        foreach (string node in bfsResult)
        {
            Console.Write(node + " ");
        }
    }
}

public class Graph
{
    private Dictionary<string, List<string>> adjacencyList;

    public Graph()
    {
        adjacencyList = new Dictionary<string, List<string>>();
    }

    public void AddEdge(string u, string v)
    {
        if (!adjacencyList.ContainsKey(u))
        {
            adjacencyList[u] = new List<string>();
        }
        adjacencyList[u].Add(v);

        // For undirected graphs, add the reverse edge as well
        if (!adjacencyList.ContainsKey(v))
        {
            adjacencyList[v] = new List<string>();
        }
        adjacencyList[v].Add(u);
    }

    public List<string> BreadthFirstSearch(string startNode)
    {
        List<string> visitedNodes = new List<string>();
        Queue<string> queue = new Queue<string>();
        HashSet<string> visited = new HashSet<string>();

        queue.Enqueue(startNode);
        visited.Add(startNode);

        while (queue.Count > 0)
        {
            string currentNode = queue.Dequeue();
            visitedNodes.Add(currentNode);

            if (adjacencyList.ContainsKey(currentNode))
            {
                foreach (string neighbor in adjacencyList[currentNode])
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }
        return visitedNodes;
    }
}