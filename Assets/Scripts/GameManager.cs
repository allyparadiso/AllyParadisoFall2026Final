using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private UIManager uiManager;
    public Juice juice;
    public CharacterController _controller;
    public Scoring scoring;
    public GameObject scoringPanel;
    public GameObject winPanel;
    public TextMeshProUGUI totalScoreText;
    public bool won;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        won = false;
        scoringPanel.SetActive(true);
        winPanel.SetActive(false);
        uiManager = UIManager.Instance;
    }

    void Update()
    {
        if (uiManager.totalScore >= 750)
        {
            Win();
        }
    }

    public void Win()
    {
        if (_controller != null)
        {
            _controller.enabled = false;
        }
        scoringPanel.SetActive(false);
        winPanel.SetActive(true);
        totalScoreText.text = $"Total Score: {Mathf.RoundToInt(uiManager.totalScore):N0}";
        juice.StopGrindSpark();
        won = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        uiManager.totalScore = 0;
        if (_controller != null)
        {
            _controller.enabled = true;
        }
        winPanel.SetActive(false);
        scoringPanel.SetActive(true);
        SceneManager.LoadScene("0");
        won = false;
    }

    public void ContinuePlaying()
    {  
        if (_controller != null)
        {
            _controller.enabled = true;
        }
        winPanel.SetActive(false);
        scoringPanel.SetActive(true);
        won = false;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
