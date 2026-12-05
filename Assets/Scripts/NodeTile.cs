using TMPro;
using UnityEngine;

public class NodeTile : MonoBehaviour
{
    [SerializeField] private Color unvisitedColor = Color.white;
    [SerializeField] private Color visitedColor = Color.yellow;
    [SerializeField] private Color startColor = Color.green;
    [SerializeField] private Color endColor = Color.red;
    [SerializeField] private Color fringeColor = Color.purple;
    [SerializeField] private Color pathColor = Color.blue;
    [SerializeField] private Color unwalkableColor = Color.black;
    [SerializeField] private Color highlightedColor = Color.pink;
    
    private MeshRenderer _renderer;
    private TMP_Text _costText;
    private Color _originalColor;
    
    [Header("Debug")]
    [SerializeField] private Vector2Int coord;
    
    private bool _isSpecialNode; // Indicates if the node is a start or end node
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _costText = GetComponentInChildren<TMP_Text>();
        if(!_costText)
            Debug.LogError("Cost Text is not assigned in the inspector.");
        _costText.text = ""; // Initialize the cost text to be empty
        _renderer = GetComponent<MeshRenderer>();
        if(!_renderer)
            Debug.LogError("Material is not assigned in the inspector.");
        _originalColor = _renderer.material.color; // Store the original color
    }
    
    public void SetCoord(Vector2Int newCoord)
    {
        coord = newCoord;
    }

    public void SetCost(int cost)
    {
        _costText.text = cost == int.MaxValue ? "" : cost.ToString();
        if(_isSpecialNode) 
            return;
        _renderer.material.color = cost == int.MaxValue ? unvisitedColor : visitedColor;
    }
    
    public void SetStartNode()
    {
        _renderer.material.color = startColor;
        _isSpecialNode = true;
        _originalColor = startColor; // Store the original color
    }
    
    public void SetEndNode()
    {
        _renderer.material.color = endColor;
        _isSpecialNode = true;
        _originalColor = endColor; // Store the original color
    }
    
    public void SetFringeNode()
    {
        if(_isSpecialNode) 
            return;
        _renderer.material.color = fringeColor;

    }
    
    public void SetVisitedNode()
    {
        if(_isSpecialNode)
            return;
        _renderer.material.color = visitedColor;
    }

    public void SetWalkableNode(bool isWalkable)
    {
        var newColor = isWalkable ? unvisitedColor : unwalkableColor;
        _renderer.material.color = newColor;
        _originalColor = newColor; // Store the original color
    }
    
    public bool IsWalkable()
    {
        return _originalColor == unvisitedColor;
    }

    public void SetPathNode()
    {
        if(_isSpecialNode)
            return;
        _renderer.material.color = pathColor;
    }
    
    // For debugging purposes, to visualize the node being highlighted
    public void SetHighlightedNode()
    {
        if(_isSpecialNode)
            return;
        _renderer.material.color = highlightedColor;
    }
    
    public void ResetColor()
    {
        if(_isSpecialNode)
            return;
        _renderer.material.color = _originalColor;
    }
    
    public Vector2Int GetCoordinates()
    {
        return coord;
    }
}
