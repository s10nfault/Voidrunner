using Boringnist.Voidrunner.EventSO;
using Boringnist.Voidrunner.Runtime.Core;
using UnityEngine;

namespace Boringnist.Voidrunner.Prototypes.Prototype01
{
    public class GameStateLogger : MonoBehaviour
    {
        [Header("Received Events")] [SerializeField]
        GameStateEventSO gameStateEvent;

        private void OnEnable()
        {
            gameStateEvent.OnEvent += OnGameStateChanged;
        }

        private void OnDisable()
        {
            gameStateEvent.OnEvent -= OnGameStateChanged;
        }

        private void OnGameStateChanged(GameState state)
        {
            Debug.Log($"Game State Changed: {state}");
        }
    }
}