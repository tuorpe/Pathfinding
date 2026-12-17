using UnityEngine;

public class AstarNode
{
    public Vector2Int Coord;
    public int GCost;
    public int HCost; // For A* algorithm, if needed
    public int FCost;
    public Vector2Int PrevCoord;
    public bool IsWalkable;

    public AstarNode(Vector2Int coord)
    {
        Coord = coord;
        GCost = int.MaxValue; // Initialize cost to a high value
        FCost = int.MaxValue; // Initialize cost to a high value
        PrevCoord = new Vector2Int(-1, -1);
        IsWalkable = true; // By default, nodes are walkable
    }
}
