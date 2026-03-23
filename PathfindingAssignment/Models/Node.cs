public class Node
{
    public int Row;
    public int Col;
    public Node? Parent;
    public int Cost;
    public int Priority;

    public Node(int row, int col)
    {
        Row = row;
        Col = col;
        Parent = null;
        Cost = 0;
        Priority = 0;
    }
}