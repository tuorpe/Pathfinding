using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace States
{
    public class StoppedState : IState
    {
        private readonly MapEditor _mapEditor;
        private readonly Button _startButton;
        private readonly Button _clearButton;
        private readonly Button _editButton;
        
        public StoppedState(MapEditor mapEditor, Button startButton, Button clearButton, Button editMapButton)
        {
            _mapEditor = mapEditor;
            _startButton = startButton;
            _clearButton = clearButton;
            _editButton = editMapButton;
        }
        public void Enter()
        {
            _startButton.onClick.AddListener(OnStartButtonClicked);
            _clearButton?.onClick.AddListener(OnClearButtonClicked);
            _editButton?.onClick.AddListener(OnEditButtonClicked);
            Debug.Log("[StoppedState] Entering Stopped State");
        }

        public void Tick()
        {
            // Implementation for updating the stopped state
        }

        public void FixedTick()
        {
            // Implementation for fixed updating the stopped state
            // Check i
        }

        public void Exit()
        {
            // Implementation for exiting the stopped state
            _startButton?.onClick.RemoveListener(OnStartButtonClicked);
            _clearButton?.onClick.RemoveListener(OnClearButtonClicked);
            _editButton?.onClick.RemoveListener(OnEditButtonClicked);
            Debug.Log("[StoppedState] Exiting Stopped State");
        }
        
        private void OnStartButtonClicked()
        {
            // Transition to the RunningState
            Debug.Log("[StoppedState] Start button clicked");
            _mapEditor.OnButtonClicked?.Invoke();
            _mapEditor.ChangeState(_mapEditor.RunningState);
        }
        
        private void OnClearButtonClicked()
        {
            // Clear the map or perform any necessary actions
            Debug.Log("[StoppedState] Clear button clicked");
            _mapEditor.OnButtonClicked?.Invoke();
            _mapEditor.OnClearMap();
        }
        
        private void OnEditButtonClicked()
        {
            // Transition to the EditingState
            Debug.Log("[StoppedState] Edit button clicked");
            _mapEditor.OnButtonClicked?.Invoke();
            _mapEditor.ChangeState(_mapEditor.EditingState);
        }
    }
}