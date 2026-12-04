using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Core
{
    [RequireComponent(typeof(Collider2D))]
    public class Button : MonoBehaviour
    {
        [SerializeField] private List<BaseButtonTriggerableObject> buttons;
        
        private bool _isPressed;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _isPressed = true;
            }
        }
        
        
    }
}