using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI")]
    public TextMeshProUGUI scoreText;

    [Header("Coin Settings")]
    public GameObject coinPrefab;
    public float spawnRange = 1.5f;

    private int score = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        SpawnNewCoin();
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
        SpawnNewCoin();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
        else
            Debug.LogWarning("⚠️ ScoreText is not assigned in GameManager!");
    }

    public void SpawnNewCoin()
    {
        if (coinPrefab == null)
        {
            Debug.LogWarning("⚠️ No coin prefab assigned in GameManager!");
            return;
        }

        float x = Random.Range(-spawnRange, spawnRange);
        float z = Random.Range(-spawnRange, spawnRange);
        Vector3 randomPos = new Vector3(x, 0.5f, z);
        Instantiate(coinPrefab, randomPos, Quaternion.identity);
    }
}
