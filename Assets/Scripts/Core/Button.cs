using System;
using UnityEngine;

namespace Core
{
    [RequireComponent(typeof(Collider2D))]
    public class Button : MonoBehaviour
    {
        private Action _action;
        private bool _isPressed;

        public event Action OnPressed
        {
            add => _action += value;
            remove => _action -= value;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            
            // if (!_isPressed) return;
            
            Debug.Log($"Button {name} pressed");
            
            _action.Invoke();
                
            _isPressed = true;
        }
    }
}