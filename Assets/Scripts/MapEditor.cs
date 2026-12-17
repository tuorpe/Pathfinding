using System;
using States;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MapEditor : StateMachineMB
{
    [SerializeField] private Button StartButton;
    [SerializeField] private Button ClearButton;
    [SerializeField] private Button EditMapButton;
    
    [Header("Debug")]
    [SerializeField] private string currentState;
    
    // States
    public IState StoppedState;
    public IState EditingState;
    public IState RunningState;
    
    //Public properties
    public Action OnButtonClicked;
    // Debug
    public Vector2 MousePosition;

    private void Awake()
    {
        StoppedState = new StoppedState(this, StartButton, ClearButton, EditMapButton);
        EditingState = new EditingState(this, StartButton, ClearButton, EditMapButton);
        RunningState = new RunningState(this, StartButton);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangeState(StoppedState);
    }
    
    private new void Update()
    {
        base.Update();
        currentState = CurrentState?.GetType().Name ?? "None";
    }

    public void OnClearMap()
    {
        Astar.Instance.ClearMap();
    }
    
    public void ToggleNodeWalkability(Vector2 worldPosition)
    {
        // Imeplement the logic to toggle the walkability of the node at the given world position
    }

}
