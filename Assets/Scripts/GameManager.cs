using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 打砖块的全局管理：分数、命数、通关与失败。
/// 关卡推进用 buildIndex + 1 自动算，不需要手动配「下一关」。
/// 过关后显示结算面板，按任意键才进入下一关。
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("界面引用")]
    public Text scoreText;
    public Text livesText;
    public GameObject resultPanel;
    public Text resultText;

    [Header("过关面板")]
    public GameObject nextPanel;
    public Text nextText;

    [Header("规则")]
    public int lives = 3;

    [Header("结算文字")]
    public string winText = "CLEAR!";
    public string loseText = "GAME OVER\n按 R 重新开始";
    public string nextTextPrefix = "Level ";

    private int score;
    private bool isOver;
    private int pendingNextScene = -1;   // -1 表示没有待跳转的关卡

    public bool IsOver { get { return isOver; } }
    public int Score { get { return score; } }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (resultPanel != null) resultPanel.SetActive(false);
        if (nextPanel != null) nextPanel.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        // Esc 退出游戏
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }

        // 过关后，按任意键或点鼠标进入下一关
        if (pendingNextScene >= 0 && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
        {
            int target = pendingNextScene;
            pendingNextScene = -1;
            SceneManager.LoadScene(target);
            return;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void LoseLife()
    {
        if (isOver) return;

        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    /// <summary>所有砖块被打碎时由 BrickSpawner 调用</summary>
    public void LevelCleared()
    {
        if (isOver) return;

        int current = SceneManager.GetActiveScene().buildIndex;
        int next = current + 1;

        if (next < SceneManager.sceneCountInBuildSettings)
        {
            // 还有下一关：停球，显示过关面板，等玩家按键
            isOver = true;
            StopBall();

            if (nextPanel != null)
            {
                nextPanel.SetActive(true);
                if (nextText != null) nextText.text = nextTextPrefix + (current + 1) + " Clear!";
            }
            pendingNextScene = next;
        }
        else
        {
            // 最后一关：结算
            Win();
        }
    }

    void StopBall()
    {
        BallController ball = FindObjectOfType<BallController>();
        if (ball != null) ball.Stop();
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (livesText != null) livesText.text = "Lives: " + lives;
    }

    void Win()
    {
        isOver = true;
        StopBall();
        resultPanel.SetActive(true);
        resultText.text = winText + "\nScore: " + score;
    }

    void GameOver()
    {
        isOver = true;
        StopBall();
        resultPanel.SetActive(true);
        resultText.text = loseText;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>进入下一关（过关面板上的按钮调用）</summary>
    public void LoadNextScene()
    {
        if (pendingNextScene < 0) return;

        int target = pendingNextScene;
        pendingNextScene = -1;
        SceneManager.LoadScene(target);
    }

    /// <summary>退出游戏。编辑器里是停止运行，打包后是真正退出。</summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
