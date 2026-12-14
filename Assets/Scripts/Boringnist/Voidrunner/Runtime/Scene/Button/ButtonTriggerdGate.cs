namespace Boringnist.Voidrunner.Runtime.Scene.Button
{ 
    public class ButtonTriggeredGate : BaseButtonTriggerableObject
    {
        protected override void OnButtonPressed()
        {
            gameObject.SetActive(false);
        }
    }
}