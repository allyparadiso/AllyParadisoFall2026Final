using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    private GameManager gameManager;
    public TextMeshProUGUI totalScoreText;
    public TextMeshProUGUI liveTrickText;
    public TextMeshProUGUI trickPopupText;

    private float popupDuration = 1.5f;
    private float totalScore;
    private Coroutine popupCoroutine;


    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        UpdateTotalScoreUI();
        ClearLiveTrick();
        if (trickPopupText != null)
        {
            trickPopupText.gameObject.SetActive(false);
        }
    }

    public void AddScore(float points, string trickName = "")
    {
        totalScore += points;
        UpdateTotalScoreUI();

        if (!string.IsNullOrEmpty(trickName))
        {
            ShowTrickPopup($"{trickName} +{Mathf.RoundToInt(points)}");
        }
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

    public void ShowTrickPopup(string message, bool isBail = false)
    {
        if (trickPopupText == null) return;

        if (popupCoroutine != null)
        {
            StopCoroutine(popupCoroutine);
        }
        popupCoroutine = StartCoroutine(PopupCoroutine(message, isBail));
    }

    private IEnumerator PopupCoroutine(string message, bool isBail)
    {
        trickPopupText.gameObject.SetActive(true);
        trickPopupText.text = message;
        trickPopupText.color = isBail ? Color.red : Color.white;

        yield return new WaitForSeconds(popupDuration);
        trickPopupText.gameObject.SetActive(false);
    }

    private void UpdateTotalScoreUI()
    {
        if (totalScoreText != null)
        {
            totalScoreText.text = $"Score: {Mathf.RoundToInt(totalScore):N0}";
        }
    }
}
