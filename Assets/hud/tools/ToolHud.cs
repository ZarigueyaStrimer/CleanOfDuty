using UnityEngine;

public class ToolHUD : MonoBehaviour
{
    public ToolManager toolManager;

    [Header("Icons")]
    public RectTransform spongeIcon;
    public RectTransform vacuumIcon;
    public RectTransform bagIcon;
    public RectTransform chanclaIcon;

    public Vector3 normalScale = new Vector3(0.7f, 0.7f, 1f);
    public Vector3 selectedScale = new Vector3(1f, 1f, 1f);

    void Update()
    {
        UpdateIcons();
    }

    void UpdateIcons()
    {
        SetScale(spongeIcon, ToolManager.Tool.Esponja);
        SetScale(vacuumIcon, ToolManager.Tool.Aspiradora);
        SetScale(bagIcon, ToolManager.Tool.BolsaBasura);
        SetScale(chanclaIcon, ToolManager.Tool.Chancla);
    }

    void SetScale(RectTransform icon, ToolManager.Tool tool)
    {
        if (icon == null) return;

        if (toolManager.currentTool == tool)
            icon.localScale = selectedScale;
        else
            icon.localScale = normalScale;
    }
}