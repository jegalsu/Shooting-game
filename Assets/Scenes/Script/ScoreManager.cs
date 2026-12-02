
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("점수 설정")]
    [SerializeField] private int scorePerSecond = 1;
    [SerializeField] private int monsterKillScore = 100;

    [Header("UI 설정")]
    [SerializeField] private TMP_Text scoreText;

    private int currentScore = 0;
    private float timer = 0f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            timer -= 1f;
            AddScore(scorePerSecond);
        }
    }

    public int CurrentScore
    {
        get { return currentScore; }
    }

    // 점수 추가
    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateScoreUI();
    }

    // 몬스터 처치 점수
    public void AddMonsterKillScore()
    {
        AddScore(monsterKillScore);
    }

    // UI 업데이트
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE : " + currentScore;
        }
    }
}
