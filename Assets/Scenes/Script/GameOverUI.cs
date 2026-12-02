
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance;

    [Header("게임오버 UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Button restartButton;

    private bool isGameOver = false;

    private void Awake()
    {
        Instance = this;

        Time.timeScale = 1f;
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }
    }

    // 게임오버 실행
    public void ShowGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        // 최종 점수 가져오기
        int finalScore = 0;

        if (ScoreManager.Instance != null)
        {
            finalScore = ScoreManager.Instance.CurrentScore;
        }

        finalScoreText.text = "SCORE: " + finalScore;

        // 게임오버 화면 표시
        gameOverPanel.SetActive(true);

        // 게임 정지
        Time.timeScale = 0f;
    }

    // 다시하기
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
