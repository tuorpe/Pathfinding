using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace States
{
    public class RunningState: IState
    {
        private Button _startButton;

        private MapEditor _mapEditor;

        public RunningState(MapEditor mapEditor, Button startButton)
        {
            _mapEditor = mapEditor;
            _startButton = startButton;
        }
        public void Enter()
        {
            // Implementation for entering the running state
            _startButton.onClick.AddListener(OnStartButtonClicked);
            //_startButton.interactable = false;
            _startButton.GetComponentInChildren<TMP_Text>().text = "Stop routing"; // Change button text to "Stop"
            Astar.Instance.RouteCalculating += OnRouteCalculating;
            Astar.Instance.StartPathFinding();
            Debug.Log("[RunningState] Entering Running State");
        }

        public void Tick()
        {
            // Implementation for updating the running state
        }

        public void FixedTick()
        {
            // Implementation for fixed updating the running state
        }

        public void Exit()
        {
            // Implementation for exiting the running state
            Astar.Instance.RouteCalculating -= OnRouteCalculating;
            _startButton.interactable = true; // Enable the button
            _startButton.transform.GetComponentInChildren<TMP_Text>().text = "Start routing"; // Change button text back to "Start"
            _startButton.onClick.RemoveListener(OnStartButtonClicked);
            Debug.Log("[RunningState] Exiting Running State");
        }
        
        private void OnStartButtonClicked()
        {
            // Transition to the RunningState
            Debug.Log("[RunningState] Stop button clicked");
            Astar.Instance.StopPathFinding();
            _mapEditor.OnButtonClicked?.Invoke();
            _mapEditor.ChangeState(_mapEditor.StoppedState);
        }
    
        private void OnRouteCalculating(bool isCalculating)
        {
            // Handle the route calculation event
            if (!isCalculating)
            {
                _mapEditor.ChangeState(_mapEditor.StoppedState); // Transition to the StoppedState
            }
        }
    }
}