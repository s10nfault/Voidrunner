using Boringnist.Voidrunner.Runtime.Data.Player;
using UnityEngine;

namespace Boringnist.Voidrunner.Runtime.Scene
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Obstacle : MonoBehaviour
    {
        [Header("Receive Player Velocity Data")]
        [SerializeField]
        private PlayerVelocitySO playerVelocitySO;

        [Header("Settings")]
        [SerializeField]
        private float blockedVelocityThreshold = 8f;

        private Rigidbody2D _rigidbody2D;
        private Collider2D _collider2D;

        private bool _isPlayerInside;

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _rigidbody2D.bodyType = RigidbodyType2D.Static;

            _collider2D = GetComponent<Collider2D>();
            _collider2D.isTrigger = false;
        }

        private void FixedUpdate()
        {
            if (!playerVelocitySO)
                return;

            bool canPass = playerVelocitySO.velocity.magnitude
                           >= blockedVelocityThreshold;

            _collider2D.isTrigger = _isPlayerInside || canPass;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
                _isPlayerInside = true;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
                _isPlayerInside = false;
        }
    }
}