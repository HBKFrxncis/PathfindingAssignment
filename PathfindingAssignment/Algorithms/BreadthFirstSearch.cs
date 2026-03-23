using System.Collections.Generic;

public class BreadthFirstSearch
{
    public static List<Node> FindPath(int[,] grid, Node start, Node goal)
    {
        Queue<Node> queue = new Queue<Node>();
        bool[,] visited = new bool[grid.GetLength(0), grid.GetLength(1)];

        queue.Enqueue(start);
        visited[start.Row, start.Col] = true;

        while (queue.Count > 0)
        {
            Node current = queue.Dequeue();

            if (current.Row == goal.Row && current.Col == goal.Col)
            {
                return BuildPath(current);
            }

            foreach (Node neighbor in GetNeighbors(grid, current))
            {
                if (!visited[neighbor.Row, neighbor.Col] && grid[neighbor.Row, neighbor.Col] != 0)
                {
                    visited[neighbor.Row, neighbor.Col] = true;
                    neighbor.Parent = current;
                    queue.Enqueue(neighbor);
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