using UnityEngine;

public static class DirtManager
{
    public static int decals;
    public static int smallTrash;
    public static int bigTrash;

    // 🔥 NUEVO: enemigos
    public static int monstersLazing;

    public static void PrintAll()
    {
        Debug.Log("=== DIRT STATUS ===");
        Debug.Log("Decals: " + decals);
        Debug.Log("Small Trash: " + smallTrash);
        Debug.Log("Big Trash: " + bigTrash);
        Debug.Log("Monsters Lazing: " + monstersLazing);
    }
}