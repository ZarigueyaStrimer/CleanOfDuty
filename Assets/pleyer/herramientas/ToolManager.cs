using UnityEngine;
using UnityEngine.InputSystem;

public class ToolManager : MonoBehaviour
{
    public enum Tool
    {
        Esponja,
        Aspiradora,
        BolsaBasura,
        Chancla
    }

    public Tool currentTool;

    void Start()
    {
        EquipTool(Tool.Esponja);
    }

    void Update()
    {
        HandleNumberInput();
        HandleScrollInput();
    }

    // =====================
    // INPUT NUMÉRICO
    // =====================
    void HandleNumberInput()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            EquipTool(Tool.Esponja);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            EquipTool(Tool.Aspiradora);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            EquipTool(Tool.BolsaBasura);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            EquipTool(Tool.Chancla);
    }

    // =====================
    // RUEDITA
    // =====================
    void HandleScrollInput()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll > 0)
            NextTool();

        if (scroll < 0)
            PreviousTool();
    }

    // =====================
    // CAMBIO DE TOOL
    // =====================
    void EquipTool(Tool newTool)
    {
        if (currentTool == newTool) return;

        currentTool = newTool;
        Debug.Log("Herramienta equipada: " + currentTool);
    }

    void NextTool()
    {
        int next = ((int)currentTool + 1) % 4;
        EquipTool((Tool)next);
    }

    void PreviousTool()
    {
        int prev = (int)currentTool - 1;
        if (prev < 0) prev = 3;

        EquipTool((Tool)prev);
    }
}