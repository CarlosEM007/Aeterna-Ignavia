using System;
using UnityEngine;

public class CookieJarMB : MonoBehaviour, IInteractable
{
    [Header("Reference")]
    [SerializeField] private AbstractGrabbableMB cookie;
    [SerializeField] private PlayerHandMB playerHand;

    [Header("Interaction")]
    [SerializeField] private string prompt = "";

    public event Action cookieTaked;

    private int cookieInJar = 0;

    public string Prompt
    {
        get => prompt;
        set => prompt = value;
    }

    public bool canInteract => cookieInJar > 0 && !playerHand.IsOccupied;

    public void Interact()
    {
        playerHand.Grab(cookie);
        cookieTaked?.Invoke();
        cookieInJar--;

        if (cookieInJar == 0) prompt = TranslateScript.EmptyJar();
    }

    public void DialogueEnds()
    {
        prompt = TranslateScript.TakeACookie();
        cookieInJar = 3;
    }
}