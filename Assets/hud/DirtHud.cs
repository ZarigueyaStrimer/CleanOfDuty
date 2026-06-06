using UnityEngine;
using TMPro;

public class DirtHUD : MonoBehaviour
{
    public TextMeshProUGUI decalsText;
    public TextMeshProUGUI smallTrashText;
    public TextMeshProUGUI bigTrashText;
    public TextMeshProUGUI enemiesText; // todavía no usado

    void Update()
    {
        decalsText.text = DirtManager.decals.ToString();
        smallTrashText.text = DirtManager.smallTrash.ToString();
        bigTrashText.text = DirtManager.bigTrash.ToString();
        enemiesText.text = DirtManager.monstersLazing.ToString();
    }
}