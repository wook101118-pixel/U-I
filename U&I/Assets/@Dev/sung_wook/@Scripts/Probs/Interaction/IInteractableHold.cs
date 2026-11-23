namespace sung_wook
{
    public interface IInteractableHold
    {
        bool CanInteract { get; }
        float HoldDuration { get; }

        void Interact();
    }

    public interface IInteractableCharge
    {
        void SetCharging(bool held);
    }
}