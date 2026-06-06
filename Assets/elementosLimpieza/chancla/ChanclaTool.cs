using UnityEngine;
using UnityEngine.InputSystem;

public class ChanclaTool : MonoBehaviour
{
    public ToolManager toolManager;

    [Header("Spawn")]
    public GameObject chanclaTriggerPrefab;
    public Transform spawnPoint;
    public float spawnDistance = 0.1f;
    public AudioSource sfxSound;
    public AudioClip chanclaClip;
    void Update()
    {
        // ❌ solo funciona si la chancla está equipada
        if (toolManager == null ||
            toolManager.currentTool != ToolManager.Tool.Chancla)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            SpawnChancla();
        }
    }

    void SpawnChancla()
    {
        if (chanclaTriggerPrefab == null || spawnPoint == null) return;

        Vector3 pos = spawnPoint.position + spawnPoint.forward * spawnDistance;
        Quaternion rot = spawnPoint.rotation;

        Instantiate(chanclaTriggerPrefab, pos, rot);
        if (sfxSound != null && chanclaClip != null)
        {
            sfxSound.pitch = Random.Range(0.95f, 1.05f);
            sfxSound.PlayOneShot(chanclaClip);
        }
    }
}