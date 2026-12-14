using System.Collections;
using Boringnist.Voidrunner.EventSO;
using UnityEngine;

namespace Boringnist.Voidrunner.Prototypes.Prototype01
{
    public class PlayerDamageFlash : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color damageColor = Color.red;
        [SerializeField] private float flashDuration = 0.15f;

        [SerializeField] private IntEventSO playerDamageEventSO;

        private Color _originalColor;
        private Coroutine _flashCoroutine;

        private void Awake()
        {
            _originalColor = spriteRenderer.color;

            if (playerDamageEventSO == null)
            {
                Debug.LogError("PlayerDamageEventSO is not assigned in PlayerDamageFlash.");
                return;
            }
        }

        public void Flash(int damageAmount)
        {
            if (!isActiveAndEnabled)
                return;

            if (_flashCoroutine != null)
                StopCoroutine(_flashCoroutine);

            _flashCoroutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            spriteRenderer.color = damageColor;

            yield return new WaitForSeconds(flashDuration);

            spriteRenderer.color = _originalColor;
            _flashCoroutine = null;
        }

        private void OnEnable()
        {
            if (playerDamageEventSO == null)
            {
                Debug.LogError("PlayerDamageEventSO is not assigned in PlayerDamageFlash.");
                return;
            }

            playerDamageEventSO.OnEvent += Flash;
        }

        private void OnDisable()
        {
            if (playerDamageEventSO != null)

                playerDamageEventSO.OnEvent -= Flash;

            if (_flashCoroutine != null)
            {
                StopCoroutine(_flashCoroutine);
                _flashCoroutine = null;
            }

            spriteRenderer.color = _originalColor;
        }
    }
}