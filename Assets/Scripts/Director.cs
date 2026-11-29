
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Director : MonoBehaviour
{
    [Header("Game Settings")]
    public float gameTime = 60f;

    [Header("Game Objects")]
    public Factory factory;
    public BasketCatch basketCatch;
    public BasketController basketController;

    [Header("Game UI")]
    public TMP_Text scoreText;
    public TMP_Text timeText;
    public TMP_Text levelText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;

    private float remainingTime;
    private int currentLevel = 1;
    private bool isGameOver = false;

    void Start()
    {
        remainingTime = gameTime;

        gameOverPanel.SetActive(false);

        UpdateDifficulty();
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver)
            return;

        // 倒數計時
        remainingTime -= Time.deltaTime;

        // 判斷遊戲是否結束
        if (remainingTime <= 0)
        {
            remainingTime = 0;
            GameOver();
            return;
        }

        UpdateDifficulty();
        UpdateUI();
    }

    void UpdateDifficulty()
    {
        float ratio = remainingTime / gameTime;

        // Level 1
        if (ratio > 2f / 3f)
        {
            currentLevel = 1;

            factory.interval = 1.2f;
            factory.speed = 3f;
            factory.bombRate = 30;
        }

        // Level 2
        else if (ratio > 1f / 3f)
        {
            currentLevel = 2;

            factory.interval = 0.8f;
            factory.speed = 5f;
            factory.bombRate = 40;
        }

        // Level 3
        else
        {
            currentLevel = 3;

            factory.interval = 0.5f;
            factory.speed = 7f;
            factory.bombRate = 50;
        }
    }

    void UpdateUI()
    {
        scoreText.text = "SCORE: " + basketCatch.score;

        timeText.text = "TIME: " +
            Mathf.CeilToInt(remainingTime);

        levelText.text = "LEVEL " + currentLevel;
    }

    void GameOver()
    {
        isGameOver = true;

        // 停止生成物件
        factory.enabled = false;

        // 停止籃子移動與計分
        basketController.enabled = false;
        basketCatch.enabled = false;

        // 清除剩餘掉落物
        ItemController[] items =
            FindObjectsByType<ItemController>(
                FindObjectsSortMode.None
            );

        foreach (ItemController item in items)
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        UpdateUI();

        // 顯示最終分數
        finalScoreText.text =
            "FINAL SCORE\n" + basketCatch.score;

        
	scoreText.gameObject.SetActive(false);
	timeText.gameObject.SetActive(false);
	levelText.gameObject.SetActive(false);
	gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}
