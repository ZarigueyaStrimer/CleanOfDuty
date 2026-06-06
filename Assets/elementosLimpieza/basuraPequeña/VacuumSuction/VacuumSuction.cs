using UnityEngine;
using UnityEngine.InputSystem;

public class VacuumSuction : MonoBehaviour
{
    public ToolManager toolManager;

    [Header("Audio")]
    public AudioSource sfxSound;
    public AudioClip vacuumLoopClip;
    bool isPlayingVacuum;
    [Range(0f, 1f)]
    public float vacuumVolume = 1f;
    [Header("Suction")]
    public float suctionRange = 6f;
    public float suctionForce = 18f;
    [Range(0f, 1f)] public float coneDotThreshold = 0.7f;

    [Header("Absorb")]
    public float absorbDistance = 0.5f;
    public Transform vacuumPoint;

    [Header("Refs")]
    public Camera playerCamera;

    void Update()
    {
        if (toolManager.currentTool != ToolManager.Tool.Aspiradora)
        {
            StopVacuumSound();
            return;
        }

        if (Mouse.current.leftButton.isPressed)
        {
            TrySuck();
            StartVacuumSound();
        }
        else
        {
            StopVacuumSound();
        }
    }

    void TrySuck()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, suctionRange);

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("TrashSmall")) continue;

            Rigidbody rb = hit.GetComponent<Rigidbody>();
            if (rb == null) continue;

            Vector3 toTrash = (hit.transform.position - playerCamera.transform.position).normalized;
            float dot = Vector3.Dot(playerCamera.transform.forward, toTrash);

            if (dot < coneDotThreshold) continue;

            Vector3 flatVacuumPos = new Vector3(
                vacuumPoint.position.x,
                hit.transform.position.y,
                vacuumPoint.position.z
            );

            Vector3 pullDir = (flatVacuumPos - hit.transform.position).normalized;
            rb.AddForce(pullDir * suctionForce, ForceMode.Acceleration);

            float flatDistance = Vector3.Distance(
                new Vector3(hit.transform.position.x, 0, hit.transform.position.z),
                new Vector3(vacuumPoint.position.x, 0, vacuumPoint.position.z)
            );

            if (flatDistance <= absorbDistance)
            {
                DirtManager.smallTrash = Mathf.Max(0, DirtManager.smallTrash - 1);

                Debug.Log("🧹 Basura aspirada");
                DirtManager.PrintAll();

                Destroy(hit.gameObject);
            }
        }
    }

    void StartVacuumSound()
    {
        if (isPlayingVacuum) return;
        if (sfxSound == null || vacuumLoopClip == null) return;

        sfxSound.clip = vacuumLoopClip;
        sfxSound.loop = true;
        sfxSound.volume = vacuumVolume;
        sfxSound.Play();

        isPlayingVacuum = true;
    }

    void StopVacuumSound()
    {
        if (!isPlayingVacuum) return;

        sfxSound.Stop();
        sfxSound.loop = false;
        isPlayingVacuum = false;
    }

    void OnDrawGizmosSelected()
    {
        if (playerCamera == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * suctionRange);
    }
}