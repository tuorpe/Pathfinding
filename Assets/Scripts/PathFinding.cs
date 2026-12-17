using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class PathFinding : SingletonMonoBehaviour<PathFinding>
{
    [Header("Grid Settings")]
    [SerializeField] private int Width;
    [SerializeField] private int Height;
    [Header("Path Settings")]
    [SerializeField] private Vector2Int StartCoord;
    [SerializeField] private Vector2Int EndCoord;
    [Header("Prefabs")]
    [SerializeField]private NodeTile TilePrefab;

    private Node[,] _mapGrid;
    private List<Node> seen = new List<Node>();
    private List<Node> queue = new List<Node>();
    private NodeTile[,] _tiles;
    private bool isRouteCalculated = false;
    
    public Action<bool> RouteCalculating;
    private new void Awake()
    {
        base.Awake();
        _mapGrid = new Node[Width, Height];
        _tiles = new NodeTile[Width, Height];
        // Go through the grid and set default cost for each node
        for (var i = 0; i < Width; i++)
        {
            for(var j = 0; j < Height; j++)
            {
                _mapGrid[i, j] = new Node(new Vector2Int(i, j));  // Initialize the node
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // Create the graphical representation of the grid
        foreach (var node in _mapGrid)
        {
            var tile = Instantiate(TilePrefab, new Vector3(node.Coord.x, node.Coord.y, 0), Quaternion.identity, transform);
            _tiles[node.Coord.x, node.Coord.y] = tile;
            tile.SetCoord(node.Coord); // Debugging: Set the coordinate of the tile for reference
        }
        // Set the cost of the start node to 0
        SetCost(StartCoord.x, StartCoord.y, 0);
        _tiles[StartCoord.x, StartCoord.y].SetStartNode();
        // Set the end coord color to the end tile color
        _tiles[EndCoord.x, EndCoord.y].SetEndNode();

        // Set the camera position to center on the grid
        SetCameraPosition();
        // Start the Dijkstra algorithm coroutine
        //StartCoroutine(nameof(Dijkstra));
        // Send event to notify that the route calculation has started
        RouteCalculating?.Invoke(true);
    }

    // Update is called once per frame
    private void Update()
    {
        if (isRouteCalculated)
        {
            DrawRoute();
            isRouteCalculated = false;
            // Send event to notify that the route calculation has finished
            RouteCalculating?.Invoke(false);
        }
    }

    private void SetCost(int x, int y, int cost)
    {
        _mapGrid[x, y].Cost = cost;
        _tiles[x, y].SetCost(cost);
    }

    private Node GetMinCostNode()
    {
        // This function will return the node with the minimum cost from the queue
        Node minNode = null;
        foreach (var node in queue)
        {
            if (minNode == null || node.Cost < minNode.Cost)
            {
                minNode = node;
            }
        }
        return minNode;
    }

    private List<Node> GetNeighbors(Node node)
    {
        var neighbors = new List<Node>();
        var startCoord = node.Coord + Vector2Int.left + Vector2Int.down;
        for (var y = 0; y < 3; y++)
        {
            for (var x = 0; x < 3; x++)
            {
                if (x == 1 && y == 1) 
                    continue; // Skip the center node
                var neighborCoord = startCoord + new Vector2Int(x, y);
                if (neighborCoord.x < 0 || neighborCoord.x >= Width || neighborCoord.y < 0 ||
                    neighborCoord.y >= Height) 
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
    
    private IEnumerator Dijkstra()
    {
        // Add all other nodes to the seen list
        foreach (var node in _mapGrid)
            queue.Add(node);
        // While the queue is not empty, take the node with the lowest cost
        while (queue.Count > 0)
        {
            var currentNode = GetMinCostNode();
            if(currentNode.Coord == EndCoord)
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
                var newCost = currentNode.Cost;
                if(neighbor.Coord.x == currentNode.Coord.x || neighbor.Coord.y == currentNode.Coord.y)
                    newCost += 10; // Horizontal or vertical move
                else
                    newCost += 14; // Diagonal move
                // - If the computed cost is lower than the neighbor's current cost
                if (newCost >= neighbor.Cost)
                    continue;
                // - - Update the neighbor's cost
                neighbor.Cost = newCost;
                // - - Set the previous coordinate of the neighbor to the current node's coordinate
                neighbor.PrevCoord = currentNode.Coord;
                // - - Update the tile's cost text
                _tiles[neighbor.Coord.x, neighbor.Coord.y].SetCost(newCost);
                _tiles[neighbor.Coord.x, neighbor.Coord.y].SetFringeNode();
                yield return null; // Wait for a short duration to visualize the update
            }
        }
    }

    private void DrawRoute()
    {
        var currentNode = _mapGrid[EndCoord.x, EndCoord.y];
        while (currentNode.Coord != StartCoord)
        {
            _tiles[currentNode.Coord.x, currentNode.Coord.y].SetPathNode();
            currentNode = _mapGrid[currentNode.PrevCoord.x, currentNode.PrevCoord.y];
        }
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
        var centerX = Width / 2f - 0.5f;
        var centerY = Height / 2f - 0.5f;
        // Calculate the distance from the camera to the grid based on the grid size and camera's field of view
        var fov = camera.fieldOfView;
        var zDistance = ((Height + 2) / 2f) / Mathf.Tan(Mathf.Deg2Rad * (fov / 2));
        camera.transform.position = new Vector3(centerX, centerY, -zDistance);
    }
    
    public void ToggleNodeWalkable(Vector2Int coord)
    {
        if (coord.x < 0 || coord.x >= Width || coord.y < 0 || coord.y >= Height)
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
        if (coord.x < 0 || coord.x >= Width || coord.y < 0 || coord.y >= Height)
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
        for(var i = 0; i < Width; i++)
        {
            for(var j = 0; j < Height; j++)
            {
                var gridNode = _mapGrid[i, j];
                gridNode.Cost = int.MaxValue;
                gridNode.PrevCoord = new Vector2Int(-1, -1);
                var tile = _tiles[i, j];
                if (tile.IsWalkable())
                {
                    tile.ResetColor();
                    tile.SetCost(gridNode.Cost);
                }
            }
        }
        // Set the cost of the start node to 0
        SetCost(StartCoord.x, StartCoord.y, 0);
        _tiles[StartCoord.x, StartCoord.y].SetStartNode();
        // Set the end coord color to the end tile color
        _tiles[EndCoord.x, EndCoord.y].SetEndNode();
    }

    public void StartPathFinding()
    {
        StartCoroutine(nameof(Dijkstra));
    }
}
