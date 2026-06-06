using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CleanableDecal : MonoBehaviour
{
    public DecalProjector decal;

    [Range(0f, 1f)]
    public float opacity = 1f;
    public float speed = 1f;
    public float cleanSpeed = 1f;

    Material mat;

    void Start()
    {
        decal = GetComponent<DecalProjector>();

        // IMPORTANTE: instancia del material (no el original)
        mat = Instantiate(decal.material);
        decal.material = mat;
        
        Apply();
    }

    public void Clean(float dt)
    {
        opacity -= speed * dt;
        opacity = Mathf.Clamp01(opacity);

        Apply();

        if (opacity <= 0f)
        {
            DirtManager.decals = Mathf.Max(0, DirtManager.decals - 1);

            Debug.Log("Decal limpiado. Restantes:");
            DirtManager.PrintAll();

            Destroy(gameObject);
        }
    }

    void Apply()
    {
        mat.SetFloat("_Opacity", opacity);
    }
}