using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


namespace States
{
    public class EditingState: IState
    {
        private readonly MapEditor _mapEditor;
        private readonly Button _startButton;
        private readonly Button _clearButton;
        private readonly Button _editButton;
        private NodeTile _currentTile;
        private bool _tileChanged;
        
        private enum TileChangeMode
        {
            undefined,
            setWalkable,
            setUnwalkable
        }
        private TileChangeMode _setTilesWalking;
        private float _mouseClickTimer;
        public EditingState(MapEditor mapEditor, Button startButton, Button clearButton, Button editMapButton)
        {
            _mapEditor = mapEditor;
            _startButton = startButton;
            _clearButton = clearButton;
            _editButton = editMapButton;
        }
        public void Enter()
        {
            // Implementation for entering the editing state
            _startButton.onClick.AddListener(OnStartButtonClicked);
            _clearButton.onClick.AddListener(OnClearButtonClicked);
            _editButton.onClick.AddListener(OnEditButtonClicked);
            _editButton.GetComponentInChildren<TMP_Text>().text = "Stop Editing"; // Change button text to "Stop Editing"
            Debug.Log("[EditingState] Entering Editing State");
        }

        public void Tick()
        {

        }

        public void FixedTick()
        {
            // Implementation for fixed updating the editing state
                        // Implementation for updating the editing state
            // If the left mouse button is clicked, toggle the walkability of the node at the mouse position
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            _mapEditor.MousePosition = mousePosition; // Update the mouse position in the MapEditor for debugging
            if(!Camera.main) 
                return;
            var ray = Camera.main.ScreenPointToRay(mousePosition);
            if(Physics.Raycast(ray, out var hit))
            {
                var newTile = hit.collider.GetComponent<NodeTile>();
                if (newTile != _currentTile)
                {
                    newTile.SetHighlightedNode();
                    _currentTile?.ResetColor(); // Reset the color of the previous tile
                    _currentTile = newTile;
                    _tileChanged = true;
                }
            }
            else
            {
                _currentTile?.ResetColor();
                _currentTile = null;
            }
            // If mouse button is held down, continuously set the walkability of the node at the mouse position to its 
            // inverted state (if it was walkable, set it to unwalkable, and vice versa)
            if(Mouse.current.leftButton.isPressed)
            {
                _mouseClickTimer += Time.fixedTime;
                if(_mouseClickTimer < 0.2f)    // Delay a bit to detect toggle vs hold
                    return;
                if (!_currentTile)
                    return;
                if(!_tileChanged)
                    return;
                if (_setTilesWalking == TileChangeMode.undefined)
                {
                    var isWalkable = _currentTile.IsWalkable();
                    _setTilesWalking = isWalkable ? TileChangeMode.setUnwalkable : TileChangeMode.setWalkable;
                    Debug.Log("[EditingState] Setting mode: " + _setTilesWalking);
                }
                _tileChanged = false; // Reset the tileChanged flag after processing the click
                var coordinates = _currentTile.GetCoordinates();
                Astar.Instance.SetWalkable(coordinates, _setTilesWalking == TileChangeMode.setWalkable);
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                if (_mouseClickTimer < 0.25f)
                {
                    // Handle a quick click (less than 0.2 seconds)
                    if (_currentTile)
                    {
                        var coordinates = _currentTile.GetCoordinates();
                        Astar.Instance.ToggleNodeWalkable(coordinates);
                    }
                }
            }
            else
            {
                _setTilesWalking = TileChangeMode.undefined; // Reset the tile change mode when the mouse button is released
                _mouseClickTimer = 0f; // Reset the timer when the mouse button is released
            }
        }

        public void Exit()
        {
            // Implementation for exiting the editing state
            _startButton.onClick.RemoveListener(OnStartButtonClicked);
            _clearButton.onClick.RemoveListener(OnClearButtonClicked);
            _editButton.onClick.RemoveListener(OnEditButtonClicked);
            _editButton.GetComponentInChildren<TMP_Text>().text = "Edit Map"; // Change button text back to "Edit Map"
            Debug.Log("[EditingState] Exiting Editing State");
        }
        
        private void OnStartButtonClicked()
        {
            // Transition to the RunningState
            Debug.Log("[EditingState] Start button clicked");
            _mapEditor.OnButtonClicked?.Invoke();
            _mapEditor.ChangeState(_mapEditor.RunningState);
        }
        
        private void OnClearButtonClicked()
        {
            // Clear the map or perform any necessary actions
            Debug.Log("[EditingState] Clear button clicked");
            _mapEditor.OnButtonClicked?.Invoke();
            _mapEditor.OnClearMap();
        }
        
        private void OnEditButtonClicked()
        {
            // Transition to the EditingState
            Debug.Log("[EditingState] Stop Editing button clicked");
            _mapEditor.OnButtonClicked?.Invoke();
            _mapEditor.ChangeState(_mapEditor.StoppedState);
        }

    }
}