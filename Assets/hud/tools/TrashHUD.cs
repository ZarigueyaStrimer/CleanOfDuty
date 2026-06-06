using UnityEngine;
using TMPro;

public class TrashHUD : MonoBehaviour
{
    public ToolManager toolManager;
    public TrashBagSystem trashBag;

    public TextMeshProUGUI warningText;

    [Header("Pulse Effect")]
    public float pulseSpeed = 6f;
    public float minScale = 0.9f;
    public float maxScale = 1.1f;

    void Update()
    {
        bool isBagEquipped = toolManager.currentTool == ToolManager.Tool.BolsaBasura;
        bool isFull = trashBag.IsFull();

        if (isBagEquipped && isFull)
        {
            warningText.gameObject.SetActive(true);
            warningText.text = "TRASH BAG FULL";

            PulseText();
        }
        else
        {
            warningText.gameObject.SetActive(false);
            ResetScale();
        }
    }

    void PulseText()
    {
        float scale = Mathf.Lerp(minScale, maxScale,
            (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);

        warningText.transform.localScale = new Vector3(scale, scale, 1f);
    }

    void ResetScale()
    {
        warningText.transform.localScale = Vector3.one;
    }
}