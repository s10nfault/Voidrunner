using Boringnist.Voidrunner.Runtime.Data.Player;
using UnityEngine;

namespace Boringnist.Voidrunner.Runtime.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerVelocityBroadcaster : MonoBehaviour
    {
        [Header("Player Velocity Data")] [SerializeField]
        private PlayerVelocitySO playerVelocitySO;

        private Rigidbody2D _rigidbody2D;

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            if (!_rigidbody2D)
            {
                Debug.LogError("Rigidbody2D component is missing on the GameObject.");
            }

            if (!playerVelocitySO)
            {
                Debug.LogError("PlayerVelocitySO is not assigned in the inspector.");
            }
        }

        private void FixedUpdate()
        {
            if (!playerVelocitySO)
                return;

            playerVelocitySO.velocity = _rigidbody2D.linearVelocity;
        }

        private void OnGUI()
        {
            var labelStyle = new GUIStyle
                { fontStyle = FontStyle.Bold, fontSize = 30, normal = { textColor = Color.red } };
            GUI.Label(new Rect(10, 10, 100, 20), $"Velocity: {playerVelocitySO.velocity.magnitude:F2}", labelStyle);
        }
    }
}