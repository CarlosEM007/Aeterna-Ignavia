using UnityEngine;

public class FogControllerMB : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        RenderSettings.fog = true;
    }
}
