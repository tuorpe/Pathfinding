using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public class Astar : SingletonMonoBehaviour<Astar>
{
    [Header("Grid Settings")]
    [SerializeField] private int width;
    [SerializeField] private int height;
    [Header("Path Settings")]
    [SerializeField] private Vector2Int startCoord;
    [SerializeField] private Vector2Int endCoord;
    [Header("Prefabs")]
    [SerializeField]private NodeTile tilePrefab;

    private AstarNode[,] _mapGrid;
    private List<AstarNode> queue = new List<AstarNode>();
    private NodeTile[,] _tiles;
    private bool isRouteCalculated = false;
    private IEnumerator pathFindingCoroutine;
    private AstarNode _currentPathDrawingNode;
    public enum TileType
    {
        Visited,
        Fringe,
        Path
    }
    public Action<bool> RouteCalculating;
    public Action<TileType> TileUpdated;
    private new void Awake()
    {
        base.Awake();
        _mapGrid = new AstarNode[width, height];
        _tiles = new NodeTile[width, height];
        // Go through the grid and set default cost for each node
        for (var i = 0; i < width; i++)
        {
            for(var j = 0; j < height; j++)
            {
                var node = new AstarNode(new Vector2Int(i, j));
                node.HCost = GetHeuristicDistance(node.Coord, endCoord); // Calculate heuristic cost for A* algorithm
                _mapGrid[i, j] = node;  // Initialize the node
                
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // Create the graphical representation of the grid
        foreach (var node in _mapGrid)
        {
            var tile = Instantiate(tilePrefab, new Vector3(node.Coord.x, node.Coord.y, 0), Quaternion.identity, transform);
            _tiles[node.Coord.x, node.Coord.y] = tile;
            tile.SetCoord(node.Coord); // Debugging: Set the coordinate of the tile for reference
        }
        // Set the cost of the start node to 0
        var startNode = _mapGrid[startCoord.x, startCoord.y];
        startNode.GCost = 0;
        startNode.FCost = startNode.HCost;
        _tiles[startCoord.x, startCoord.y].SetStartNode();
        // Set the end coord color to the end tile color
        _tiles[endCoord.x, endCoord.y].SetEndNode();

        // Set the camera position to center on the grid
        SetCameraPosition();
        // Start the Dijkstra algorithm coroutine
        //StartCoroutine(nameof(Dijkstra));
        // Send event to notify that the route calculation has started
        RouteCalculating?.Invoke(true);
        pathFindingCoroutine = AstarLogic();
    }

    // Update is called once per frame
    private void Update()
    {
        if (isRouteCalculated)
        {
            DrawRoute();
            // Send event to notify that the route calculation has finished
            RouteCalculating?.Invoke(false);
        }
    }

    private void SetCost(int x, int y, int cost)
    {
        _mapGrid[x, y].GCost = cost;
        _tiles[x, y].SetCost(cost);
    }

    private AstarNode GetMinCostNode()
    {
        // This function will return the node with the minimum cost from the queue
        AstarNode minNode = null;
        foreach (var node in queue)
        {
            if (minNode == null || node.GCost < minNode.GCost)
            {
                minNode = node;
            }
        }
        return minNode;
    }

    private AstarNode GetMinFCostNode()
    {
        // This function will return the node with the minimum total cost (Cost + HeuristicCost) from the queue
        AstarNode minNode = null;
        foreach (var node in queue)
        {
            if (minNode == null || node.FCost < minNode.FCost)
            {
                minNode = node;
            }
        }
        return minNode;
    }
    
    private int GetHeuristicDistance(Vector2Int start, Vector2Int end)
    {
        var xDistance    = 10f * (start.x - end.x); 
        var yDistance    = 10f * (start.y - end.y);
        return (int)MathF.Sqrt(xDistance * xDistance + yDistance * yDistance);
    }
    private List<AstarNode> GetNeighbors(AstarNode node)
    {
        var neighbors = new List<AstarNode>();
        var startCoord = node.Coord + Vector2Int.left + Vector2Int.down;
        for (var y = 0; y < 3; y++)
        {
            for (var x = 0; x < 3; x++)
            {
                if (x == 1 && y == 1) 
                    continue; // Skip the center node
                var neighborCoord = startCoord + new Vector2Int(x, y);
                if (neighborCoord.x < 0 || neighborCoord.x >= width || neighborCoord.y < 0 ||
                    neighborCoord.y >= height) 
                    continue;
                if(!_mapGrid[neighborCoord.x, neighborCoord.y].IsWalkable)
                    continue; // Skip non-walkable nodes
                // Skip diagonal neighbors if both of the adjacent nodes are not walkable
                // i.e. do not allow going through diagonal walls
                var coord = new Vector2Int(x, y);
                try
                {
                    switch (coord)
                    {
                        case { x: 0, y: 0 }: // Lower left
                            if (!_mapGrid[neighborCoord.x + 1, neighborCoord.y].IsWalkable &&
                                !_mapGrid[neighborCoord.x, neighborCoord.y + 1].IsWalkable)
                                continue;
                            break;
                        case { x: 0, y: 2 }: // Upper left
                            if (!_mapGrid[neighborCoord.x, neighborCoord.y -1].IsWalkable &&
                                !_mapGrid[neighborCoord.x + 1, neighborCoord.y].IsWalkable)
                                continue;
                            break;
                        case { x: 2, y: 0 }: // Lower right
                            if (!_mapGrid[neighborCoord.x - 1, neighborCoord.y].IsWalkable &&
                                !_mapGrid[neighborCoord.x, neighborCoord.y + 1].IsWalkable)
                                continue;
                            break;
                        case { x: 2, y: 2 }: // Upper right
                            if (!_mapGrid[neighborCoord.x - 1, neighborCoord.y].IsWalkable &&
                                !_mapGrid[neighborCoord.x, neighborCoord.y - 1].IsWalkable)
                                continue;
                            break;

                    }
                }
                catch (IndexOutOfRangeException)
                {
                    continue; // Skip if the adjacent nodes are out of bounds
                }
                neighbors.Add(_mapGrid[neighborCoord.x, neighborCoord.y]);
            }
        }
        return neighbors;
    }
    
    private IEnumerator AstarLogic()
    {
        // Add start node to the queue and set its total cost
        var startNode = _mapGrid[startCoord.x, startCoord.y];
        startNode.GCost = 0;
        startNode.FCost = startNode.HCost;

        queue.Add(startNode);
        // While the queue is not empty, take the node with the lowest cost
        while (queue.Count > 0)
        {
            //var currentNode = GetMinCostNode();
            var currentNode = GetMinFCostNode();
            if(currentNode.Coord == endCoord)
            {
                Debug.Log("Reached the end node!");
                isRouteCalculated = true;
                break;
            }
            queue.Remove(currentNode);
            _tiles[currentNode.Coord.x, currentNode.Coord.y].SetVisitedNode();
            // - Go through all the neighbors of the current node
            var neighbors = GetNeighbors(currentNode);
            // - Compute cost to reach each neighbor
            foreach (var neighbor in neighbors)
            {
                var newCost = currentNode.GCost;
                if(neighbor.Coord.x == currentNode.Coord.x || neighbor.Coord.y == currentNode.Coord.y)
                    newCost += 10; // Horizontal or vertical move
                else
                    newCost += 14; // Diagonal move
                // - If the computed cost is lower than the neighbor's current cost
                if (newCost >= neighbor.GCost)
                    continue;
                // - - Update the neighbor's costs
                neighbor.GCost = newCost;
                neighbor.FCost = newCost + neighbor.HCost;
                // - - Set the previous coordinate of the neighbor to the current node's coordinate
                neighbor.PrevCoord = currentNode.Coord;
                // - - Update the tile's cost text
                _tiles[neighbor.Coord.x, neighbor.Coord.y].SetCost(newCost);
                _tiles[neighbor.Coord.x, neighbor.Coord.y].SetFringeNode();
                TileUpdated?.Invoke(TileType.Fringe);
                if(queue.Contains(neighbor))
                    continue;
                queue.Add(neighbor);
                yield return null; // Wait for a short duration to visualize the update
            }

            yield return null;
        }
        Debug.Log("A* algorithm completed!");
    }

    private void DrawRoute()
    {
        if(_mapGrid[endCoord.x, endCoord.y].PrevCoord == new Vector2Int(-1, -1))
        {
            Debug.Log("No path found!");
            return;
        }
        _currentPathDrawingNode ??= _mapGrid[endCoord.x, endCoord.y];
        if (_currentPathDrawingNode.Coord == startCoord)
        {
            isRouteCalculated = false;
            _currentPathDrawingNode = null;
            return;
        }
        _tiles[_currentPathDrawingNode.Coord.x, _currentPathDrawingNode.Coord.y].SetPathNode();
        _currentPathDrawingNode = _mapGrid[_currentPathDrawingNode.PrevCoord.x, _currentPathDrawingNode.PrevCoord.y];
        TileUpdated?.Invoke(TileType.Path);

    }
    
    private void SetCameraPosition()
    {
        var camera = Camera.main;
        if (camera == null)
        {
            Debug.LogError("Main camera not found!");
            return;
        }
        // Calculate the center of the grid
        var centerX = width / 2f - 0.5f;
        var centerY = height / 2f - 0.5f;
        // Calculate the distance from the camera to the grid based on the grid size and camera's field of view
        var fov = camera.fieldOfView;
        var zDistance = ((height + 2) / 2f) / Mathf.Tan(Mathf.Deg2Rad * (fov / 2));
        camera.transform.position = new Vector3(centerX, centerY, -zDistance);
    }
    
    public void ToggleNodeWalkable(Vector2Int coord)
    {
        if (coord.x < 0 || coord.x >= width || coord.y < 0 || coord.y >= height)
        {
            Debug.LogError("Coordinate out of bounds!");
            return;
        }
        var isWalkable = !_mapGrid[coord.x, coord.y].IsWalkable;
        _mapGrid[coord.x, coord.y].IsWalkable = isWalkable;
        _tiles[coord.x, coord.y].SetWalkableNode(isWalkable);
    }
    
    
    public void SetWalkable(Vector2Int coord, bool isWalkable)
    {
        if (coord.x < 0 || coord.x >= width || coord.y < 0 || coord.y >= height)
        {
            Debug.LogError("Coordinate out of bounds!");
            return;
        }
        _mapGrid[coord.x, coord.y].IsWalkable = isWalkable;
        _tiles[coord.x, coord.y].SetWalkableNode(isWalkable);
    }

    public void ClearMap()
    {
        // Implement logic to reset the map, clear costs, and reset node states
        for(var i = 0; i < width; i++)
        {
            for(var j = 0; j < height; j++)
            {
                var gridNode = _mapGrid[i, j];
                gridNode.GCost = int.MaxValue;
                gridNode.FCost = int.MaxValue; // Initialize cost to a high value
                gridNode.PrevCoord = new Vector2Int(-1, -1);
                var tile = _tiles[i, j];
                if (!tile.IsWalkable()) 
                    continue;
                tile.ResetColor();
                tile.SetCost(gridNode.GCost);
            }
        }
        // Set the cost of the start node to 0
        SetCost(startCoord.x, startCoord.y, 0);
        _tiles[startCoord.x, startCoord.y].SetStartNode();
        // Set the end coord color to the end tile color
        _tiles[endCoord.x, endCoord.y].SetEndNode();
    }

    public void StartPathFinding()
    {
        pathFindingCoroutine = AstarLogic();
        StartCoroutine(pathFindingCoroutine);
    }
    
    public void StopPathFinding()
    {
        if (pathFindingCoroutine != null)
        {
            StopCoroutine(pathFindingCoroutine);
            Debug.Log("Pathfinding stopped.");
        }
    }
}
