using UnityEngine;

public class DirtInitializer : MonoBehaviour
{
    void Awake()
    {
        DirtManager.decals = GameObject.FindGameObjectsWithTag("Decal").Length;
        DirtManager.smallTrash = GameObject.FindGameObjectsWithTag("TrashSmall").Length;
        DirtManager.bigTrash = GameObject.FindGameObjectsWithTag("TrashBig").Length;
        DirtManager.monstersLazing = GameObject.FindGameObjectsWithTag("enemy").Length;

        DirtManager.PrintAll();
    }
}