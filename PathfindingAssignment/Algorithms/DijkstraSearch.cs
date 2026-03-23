using System.Collections.Generic;

public class DijkstraSearch
{
    public static List<Node>? FindPath(int[,] grid, Node start, Node goal)
    {
        List<Node> open = new List<Node>();
        bool[,] closed = new bool[grid.GetLength(0), grid.GetLength(1)];
        int[,] bestCost = new int[grid.GetLength(0), grid.GetLength(1)];

        for (int r = 0; r < grid.GetLength(0); r++)
        {
            for (int c = 0; c < grid.GetLength(1); c++)
            {
                bestCost[r, c] = int.MaxValue;
            }
        }

        start.Cost = 0;
        open.Add(start);
        bestCost[start.Row, start.Col] = 0;

        while (open.Count > 0)
        {
            open.Sort((a, b) => a.Cost.CompareTo(b.Cost));
            Node current = open[0];
            open.RemoveAt(0);

            if (closed[current.Row, current.Col])
            {
                continue;
            }

            closed[current.Row, current.Col] = true;

            if (current.Row == goal.Row && current.Col == goal.Col)
            {
                return BuildPath(current);
            }

            foreach (Node neighbor in GetNeighbors(grid, current))
            {
                if (grid[neighbor.Row, neighbor.Col] == 0)
                {
                    continue;
                }

                if (closed[neighbor.Row, neighbor.Col])
                {
                    continue;
                }

                int newCost = current.Cost + grid[neighbor.Row, neighbor.Col];

                if (newCost < bestCost[neighbor.Row, neighbor.Col])
                {
                    neighbor.Cost = newCost;
                    neighbor.Parent = current;
                    bestCost[neighbor.Row, neighbor.Col] = newCost;
                    open.Add(neighbor);
                }
            }
        }

        return null;
    }

    private static List<Node> BuildPath(Node node)
    {
        List<Node> path = new List<Node>();

        while (node != null)
        {
            path.Add(node);
            node = node.Parent;
        }

        path.Reverse();
        return path;
    }

    private static List<Node> GetNeighbors(int[,] grid, Node node)
    {
        List<Node> neighbors = new List<Node>();

        int r = node.Row;
        int c = node.Col;

        // N E S W
        if (r - 1 >= 0) neighbors.Add(new Node(r - 1, c));
        if (c + 1 < grid.GetLength(1)) neighbors.Add(new Node(r, c + 1));
        if (r + 1 < grid.GetLength(0)) neighbors.Add(new Node(r + 1, c));
        if (c - 1 >= 0) neighbors.Add(new Node(r, c - 1));

        return neighbors;
    }
}