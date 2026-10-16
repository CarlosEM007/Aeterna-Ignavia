using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class TvStaticQuadMB : MonoBehaviour
{
    [Header("Noise")]
    [SerializeField] private int width = 160;
    [SerializeField] private int height = 90;
    [SerializeField] private float refreshRate = 0.05f;
    [SerializeField, Range(0f, 1f)] private float intensity = 0.6f;

    [Header("Scanlines")]
    [SerializeField] private bool scanlines = true;

    private Texture2D noiseTexture;
    private Material screenMaterial;
    private Color32[] pixels;
    private float timer;

    private void Awake()
    {
        // Textura pequena e pixelada: esticada no Quad, vira o "chuvisco" grosso de TV antiga
        noiseTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        noiseTexture.filterMode = FilterMode.Point;
        pixels = new Color32[width * height];

        // .material cria uma cópia só deste Quad, para não alterar o material original no projeto
        screenMaterial = GetComponent<MeshRenderer>().material;
        screenMaterial.mainTexture = noiseTexture;

        Refresh();
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer < refreshRate) return;

        timer = 0f;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < pixels.Length; i++)
        {
            float value = Random.value * intensity;

            // Linhas pares mais escuras = efeito de linhas de TV de tubo
            if (scanlines && (i / width) % 2 == 0)
                value *= 0.5f;

            byte v = (byte)(value * 255);
            pixels[i] = new Color32(v, v, v, 255);
        }

        noiseTexture.SetPixels32(pixels);
        noiseTexture.Apply();
    }

    private void OnDestroy()
    {
        Destroy(noiseTexture);
        Destroy(screenMaterial);
    }
}
