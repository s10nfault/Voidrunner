using System;
using UnityEngine;

namespace Boringnist.Voidrunner.Runtime.Scene.Button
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

        private void Start()
        {
            _isPressed = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (_isPressed)
                {
                    return;
                }

                _action.Invoke();

                _isPressed = true;
            }
        }
    }
}