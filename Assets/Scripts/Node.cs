using UnityEngine;

public class Node
{
    public Vector2Int Coord;
    public int Cost;
    public int HeuristicCost; // For A* algorithm, if needed
    public int TotalCost;
    public Vector2Int PrevCoord;
    public bool IsWalkable;

    public Node(Vector2Int coord)
    {
        Coord = coord;
        Cost = int.MaxValue; // Initialize cost to a high value
        PrevCoord = new Vector2Int(-1, -1);
        IsWalkable = true; // By default, nodes are walkable
    }
}
