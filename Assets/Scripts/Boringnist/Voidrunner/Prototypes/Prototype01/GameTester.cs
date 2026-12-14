using Boringnist.Voidrunner.EventSO;
using UnityEngine;

namespace Boringnist.Voidrunner.Prototypes.Prototype01
{
    public class GameTester : MonoBehaviour
    {
        [Header("Received Events")] [SerializeField]
        private VoidEventSO gameOverEvent;

        [SerializeField] private VoidEventSO gameWinEvent;

        [Header("Broadcasted Events")] [SerializeField]
        private VoidEventSO gameTransitionEvent;

        [SerializeField] private VoidEventSO gameRestartEvent;

        private void Awake()
        {
            if (gameOverEvent == null)
            {
                Debug.Log("gameOverEvent is not assigned to a valid instance.");
            }

            if (gameWinEvent == null)
            {
                Debug.Log("gameWinEvent is not assigned to a valid instance.");
            }

            if (gameTransitionEvent == null)
            {
                Debug.Log("gameTransitionEvent is not assigned to a valid instance.");
            }

            if (gameRestartEvent == null)
            {
                Debug.Log("gameRestartEvent is not assigned to a valid instance.");
            }
        }

        private void OnEnable()
        {
            if (gameOverEvent != null) gameOverEvent.OnEvent += OnGameOverEvent;

            if (gameWinEvent != null) gameWinEvent.OnEvent += OnGameWinEvent;
        }

        private void OnDisable()
        {
            if (gameOverEvent != null) gameOverEvent.OnEvent -= OnGameOverEvent;
            
            if (gameWinEvent != null) gameWinEvent.OnEvent -= OnGameWinEvent;
        }

        private void OnGameWinEvent()
        {
            if (gameTransitionEvent)
            {
                gameTransitionEvent.Invoke();
            }
            else
            {
                Debug.Log("gameTransitionEvent is not assigned to a valid instance.");
            }
        }

        private void OnGameOverEvent()
        {
            if (gameRestartEvent)
            {
                gameRestartEvent.Invoke();
            }
            else
            {
                Debug.Log("gameRestartEvent is not assigned to a valid instance.");
            }
        }
    }
}