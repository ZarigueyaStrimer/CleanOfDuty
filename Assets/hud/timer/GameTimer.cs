using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float startTime = 120f;
    float currentTime;

    bool gameEnded;

    public TextMeshProUGUI timerText;

    void Start()
    {
        currentTime = startTime;
    }

    void Update()
    {
        if (!gameEnded)
        {
            currentTime -= Time.deltaTime;

            if (currentTime <= 0f)
            {
                currentTime = 0f;
                Lose();
            }

            CheckWinCondition();
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        timerText.text = Mathf.CeilToInt(currentTime).ToString();
    }

    void CheckWinCondition()
    {
        if (DirtManager.decals == 0 &&
            DirtManager.smallTrash == 0 &&
            DirtManager.bigTrash == 0 &&
            DirtManager.monstersLazing == 0)
        {
            Win();
        }
    }

    void Win()
    {
        if (gameEnded) return;

        gameEnded = true;
        Debug.Log("🏆 GANASTE");
    }

    void Lose()
    {
        if (gameEnded) return;

        gameEnded = true;
        Debug.Log("💀 PERDISTE");
    }
}