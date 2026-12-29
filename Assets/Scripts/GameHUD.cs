
using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [Header("HUD Text")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI tiltXText;
    public TextMeshProUGUI tiltYText;

    private float elapsedTime = 0f;

    void Update()
    {
        elapsedTime += Time.deltaTime;

        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void UpdateSpeed(float speed)
    {
        speedText.text = $"{speed:0.0} M/S";
    }

    public void UpdateTilt(float x, float y)
    {
        tiltXText.text = $"X: {x:0}°";
        tiltYText.text = $"Y: {y:0}°";
    }
}
