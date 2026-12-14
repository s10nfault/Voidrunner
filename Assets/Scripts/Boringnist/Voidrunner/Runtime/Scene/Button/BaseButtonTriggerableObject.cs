using UnityEngine;

namespace Boringnist.Voidrunner.Runtime.Scene.Button
{
    public abstract class BaseButtonTriggerableObject : MonoBehaviour
    {
        [SerializeField] private global::Boringnist.Voidrunner.Runtime.Scene.Button.Button button;

        protected void Awake()
        {
            if (!button)
            {
                Debug.LogError($"Button is not assigned in {nameof(BaseButtonTriggerableObject)} on {gameObject.name}");
            }
        }

        protected void OnEnable()
        {
            button.OnPressed += OnButtonPressed;
        }

        protected void OnDisable()
        {
            button.OnPressed -= OnButtonPressed;
        }

        protected abstract void OnButtonPressed();
    }
}