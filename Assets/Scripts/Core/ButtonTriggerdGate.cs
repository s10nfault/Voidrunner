namespace Core
{ 
    public class ButtonTriggeredGate : BaseButtonTriggerableObject
    {
        protected override void OnButtonPressed()
        {
            gameObject.SetActive(false);
        }
    }
}