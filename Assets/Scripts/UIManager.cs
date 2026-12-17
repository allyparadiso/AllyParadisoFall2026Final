using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI liveTrickText;
    public float totalScore;


    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        UpdateTotalScoreUI();
        ClearLiveTrick();
    }

    public void AddScore(float points, string trickName = "")
    {
        totalScore += points;
        UpdateTotalScoreUI();
    }

    public void UpdateLiveTrick(string statusText)
    {
        if (liveTrickText == null) return;
        liveTrickText.gameObject.SetActive(true);
        liveTrickText.text = statusText;
    }

    public void ClearLiveTrick()
    {
        if (liveTrickText == null) return;
        liveTrickText.text = "";
        liveTrickText.gameObject.SetActive(false);
    }

    private void UpdateTotalScoreUI()
    {
        if (totalScoreText != null)
        {
            totalScoreText.text = $"{Mathf.RoundToInt(totalScore):N0}";
        }
    }
}
