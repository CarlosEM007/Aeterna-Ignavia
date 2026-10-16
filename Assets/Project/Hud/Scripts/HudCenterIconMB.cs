using UnityEngine;
using UnityEngine.UI;

public class HudCenterIconMB : AbstractHudInteract
{
    [Header("Sprites")]
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
        ApplyState(IconCenterState.Inactive);
    }

    protected override void onChangeTarget(IInteractable interactable)
    {
        bool active = interactable != null && interactable.canInteract;
        ApplyState(active ? IconCenterState.Active : IconCenterState.Inactive);
    }

    private void ApplyState(IconCenterState state)
    {
        image.sprite = state == IconCenterState.Active ? activeSprite : inactiveSprite;
    }
}
