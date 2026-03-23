using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter map name: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("No map name entered.");
            return;
        }

        string fileName = name + "Map.txt";

        if (!File.Exists(fileName))
        {
            Console.WriteLine("Map file not found!");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);

        string[] sizeParts = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int rows = int.Parse(sizeParts[0]);
        int cols = int.Parse(sizeParts[1]);

        string[] startParts = lines[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Node start = new Node(int.Parse(startParts[0]), int.Parse(startParts[1]));

        string[] goalParts = lines[2].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Node goal = new Node(int.Parse(goalParts[0]), int.Parse(goalParts[1]));

        int[,] grid = new int[rows, cols];

        for (int r = 0; r < rows; r++)
        {
            string[] terrainParts = lines[r + 3].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int c = 0; c < cols; c++)
            {
                grid[r, c] = int.Parse(terrainParts[c]);
            }
        }

        Console.WriteLine("\nMap loaded:\n");
        PrintGrid(grid, start, goal, null);

Console.WriteLine("Choose algorithm: BFS, DFS, DIJKSTRA or ASTAR");
string? choice = Console.ReadLine();

List<Node>? path;
string algorithmName;

if (choice?.ToUpper() == "DFS")
{
    path = DepthFirstSearch.FindPath(grid, start, goal);
    algorithmName = "DepthFirst";
}
else if (choice?.ToUpper() == "DIJKSTRA")
{
    path = DijkstraSearch.FindPath(grid, start, goal);
    algorithmName = "Dijkstra";
}
else if (choice?.ToUpper() == "ASTAR")
{
    path = AStarSearch.FindPath(grid, start, goal);
    algorithmName = "AStar";
}
else
{
    path = BreadthFirstSearch.FindPath(grid, start, goal);
    algorithmName = "BreadthFirst";
}

        if (path == null)
        {
            Console.WriteLine("\nNo path found.");
            return;
        }

        Console.WriteLine("\nPath found:\n");
        PrintGrid(grid, start, goal, path);

        Console.WriteLine("\nPath coordinates:");
        foreach (Node node in path)
        {
            Console.WriteLine($"{node.Row} {node.Col}");
        }
        if (algorithmName == "AStar")
{
    Console.WriteLine($"\nOpen list sorted: {AStarSearch.SortCount} times");
}
        int totalCost = 0;
foreach (Node node in path)
{
    if (!(node.Row == start.Row && node.Col == start.Col))
    {
        totalCost += grid[node.Row, node.Col];
    }
}

Console.WriteLine($"\nTotal path cost: {totalCost}");

        string outputFile = name + "Path_" + algorithmName + ".txt";
        using (StreamWriter writer = new StreamWriter(outputFile))
{
    foreach (Node node in path)
    {
        writer.WriteLine($"{node.Row} {node.Col}");
    }

    if (algorithmName == "AStar")
    {
        writer.WriteLine($"Open list sorted: {AStarSearch.SortCount}");
    }
}

        Console.WriteLine($"\nPath saved to {outputFile}");
    }

    static void PrintGrid(int[,] grid, Node start, Node goal, List<Node>? path)
    {
        for (int r = 0; r < grid.GetLength(0); r++)
        {
            for (int c = 0; c < grid.GetLength(1); c++)
            {
                bool isPath = false;

                if (path != null)
                {
                    foreach (Node node in path)
                    {
                        if (node.Row == r && node.Col == c)
                        {
                            isPath = true;
                            break;
                        }
                    }
                }

                if (r == start.Row && c == start.Col)
                {
                    Console.Write("S ");
                }
                else if (r == goal.Row && c == goal.Col)
                {
                    Console.Write("G ");
                }
                else if (isPath)
                {
                    Console.Write("* ");
                }
                else if (grid[r, c] == 0)
                {
                    Console.Write("# ");
                }
                else
                {
                    Console.Write(". ");
                }
            }

            Console.WriteLine();
        }
    }
}