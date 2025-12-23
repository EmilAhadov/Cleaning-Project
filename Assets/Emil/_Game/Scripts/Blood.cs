using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Blood : MonoBehaviour, ICleanable
{
    [SerializeField] private DecalProjector projector;

    private float fade = 1f;

    public void Clean()
    {
        fade = Mathf.Clamp01(fade - 0.4f);
        projector.fadeFactor = fade;

        if (fade <= 0f)
        {
            gameObject.SetActive(false);
        }
    }

}
