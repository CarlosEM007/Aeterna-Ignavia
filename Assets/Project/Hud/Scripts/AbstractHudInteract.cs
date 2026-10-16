using UnityEngine;

public abstract class AbstractHudInteract  : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private PlayerInteractMB playerInteract;

    private IInteractable currentTarget;

    private void OnEnable() => playerInteract.targetChanged += HandleTargetChanged;
    private void OnDisable() => playerInteract.targetChanged -= HandleTargetChanged;

    // O alvo pode mudar de estado sem deixar de ser o alvo (ex.: a porta destrancou),
    // então a HUD é atualizada todo frame com o alvo atual
    private void Update() => onChangeTarget(currentTarget);

    private void HandleTargetChanged(IInteractable interactable)
    {
        currentTarget = interactable;
        onChangeTarget(interactable);
    }

    protected virtual void onChangeTarget(IInteractable interactable) { }
}
