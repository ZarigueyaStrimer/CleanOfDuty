using UnityEngine;
using UnityEngine.InputSystem;

public class TrashBagSystem : MonoBehaviour
{
    [Header("Bolsa")]
    public int maxCapacity = 5;
    int currentTrash = 0;

    [Header("Raycast")]
    public float interactDistance = 2.5f;
    public Camera playerCamera;
    public ToolManager toolManager;

    [Header("Audio")]
    public AudioSource sfxSound;
    public AudioClip pickTrashClip;
    public AudioClip dropTrashClip;
    public AudioClip fullBagClip; // ❌ intento de recoger con bolsa llena

    public bool IsFull()
    {
        return currentTrash >= maxCapacity;
    }
    void Update()
    {
        if (toolManager.currentTool != ToolManager.Tool.BolsaBasura)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            // 🗑️ BASURA GRANDE
            if (hit.collider.CompareTag("TrashBig"))
            {
                if (currentTrash >= maxCapacity)
                {
                    PlaySFX(fullBagClip);
                    Debug.Log("❌ Bolsa llena");
                    return;
                }

                currentTrash++;

                DirtManager.bigTrash = Mathf.Max(0, DirtManager.bigTrash - 1);

                PlaySFX(pickTrashClip);

                Debug.Log("🗑️ Basura recogida (" + currentTrash + "/" + maxCapacity + ")");
                DirtManager.PrintAll();

                Destroy(hit.collider.gameObject);
                return;
            }

            // 🛢️ TACHO
            if (hit.collider.CompareTag("TrashCan"))
            {
                if (currentTrash > 0)
                {
                    currentTrash = 0;
                    PlaySFX(dropTrashClip);

                    Debug.Log("🛢️ Tiraste la basura");
                }
                else
                {
                    Debug.Log("ℹ️ Bolsa vacía");
                }

                return;
            }
        }
    }

    void PlaySFX(AudioClip clip)
    {
        if (sfxSound == null || clip == null) return;

        sfxSound.pitch = Random.Range(0.95f, 1.05f);
        sfxSound.PlayOneShot(clip);
    }
}