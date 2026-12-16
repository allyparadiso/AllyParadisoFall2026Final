using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private UIManager uiManager;
    public CharacterController _controller;
    public Scoring scoring;
    public GameObject scoringPanel;
    public GameObject winPanel;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        scoring = GetComponent<Scoring>();
        scoringPanel.SetActive(true);
        winPanel.SetActive(false);
        uiManager = UIManager.Instance;
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (scoring.currentGrindPoints >= 500)
        {
            Win();
        }
    }

    public void Win()
    {
        _controller.enabled = false;
        scoringPanel.SetActive(false);
        winPanel.SetActive(true);
        //win game
    }

    public void Restart()
    {
        uiManager.totalScore = 0;
        _controller.enabled = true;
        winPanel.SetActive(false);
        scoringPanel.SetActive(true);
        SceneManager.LoadScene("0");
    }

    public void ContinuePlaying()
    {
        winPanel.SetActive(false);
        scoringPanel.SetActive(true);
    }
}
