using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreditsChangeMB : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private RawImage image;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;

    [Header("Player")]
    [SerializeField] private PlayerMoveMB playerMove;
    [SerializeField] private PlayerLookMB playerLook;

    [Header("Sprites")]
    [SerializeField] private Texture Cookie;
    [SerializeField] private Texture Monkey;

    [Header("Audio Clip")]
    [SerializeField] private AudioClip switchSlide;

    private void Start()
    {
        SetPlayerControls(false);
        StartCoroutine(StartSlides());
    }

    private IEnumerator StartSlides()
    {
        AudioManagerMB.Instance.PlaySFX(switchSlide);

        image.texture = Monkey;
        title.text = TranslateScript.GameMadeBy();
        description.text = "Carlos E. Menegassi";

        yield return new WaitForSeconds(3);

        AudioManagerMB.Instance.PlaySFX(switchSlide);

        image.texture = Cookie;
        title.text = TranslateScript.MadeFor();
        description.text = "Cookie Jam #5";

        yield return new WaitForSeconds(3);

        AudioManagerMB.Instance.PlaySFX(switchSlide);

        image.gameObject.SetActive(false);
        title.text = TranslateScript.Thanks();
        description.text = TranslateScript.Remenber();

        yield return new WaitForSeconds(3);

        AudioManagerMB.Instance.StopMusic();
        SceneManager.LoadScene("Menu");
    }

    private void SetPlayerControls(bool enabled)
    {
        playerMove.enabled = enabled;
        playerLook.enabled = enabled;
    }
}
