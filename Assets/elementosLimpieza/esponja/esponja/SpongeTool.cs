using UnityEngine;
using UnityEngine.InputSystem;

public class SpongeTool : MonoBehaviour
{
    public Camera cam;
    public float range = 2f;
    public ToolManager toolManager;

    [Header("Audio")]
    public AudioSource sfxSound;
    public AudioClip scrubLoopClip;
    public float scrubVolume = 1f;

    bool isScrubbing;

    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            bool isCleaning = Clean();

            if (isCleaning)
                StartScrubSound();
            else
                StopScrubSound();
        }
        else
        {
            StopScrubSound();
        }
    }

    bool Clean()
    {
        if (cam == null) return false;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            CleanableDecal decal = hit.collider.GetComponentInParent<CleanableDecal>();

            if (decal != null)
            {
                decal.Clean(Time.deltaTime);
                return true; // 👈 ESTÁS LIMPIANDO
            }
        }

        return false; // 👈 NO HAY SUCIEDAD
    }

    void StartScrubSound()
    {
        if (isScrubbing) return;
        if (sfxSound == null || scrubLoopClip == null) return;

        sfxSound.clip = scrubLoopClip;
        sfxSound.loop = true;
        sfxSound.volume = scrubVolume;
        sfxSound.Play();

        isScrubbing = true;
    }

    void StopScrubSound()
    {
        if (!isScrubbing) return;

        sfxSound.Stop();
        sfxSound.loop = false;
        isScrubbing = false;
    }
}