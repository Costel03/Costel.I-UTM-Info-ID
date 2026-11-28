using UnityEngine;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int startingLives = 3;

    private int coins;
    private int lives;
    private Vector3 checkpoint = new Vector3(-7f, 0f, 0f);
    private PlayerController2D player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        lives = startingLives;
    }

    private void Start()
    {
        player = FindAnyObjectByType<PlayerController2D>();
        UpdateUI();
    }

    public void SetCheckpoint(Vector3 position)
    {
        checkpoint = position;
    }

    public void AddCoin(int amount)
    {
        coins += amount;
        UpdateUI();
    }

    public void PlayerHit()
    {
        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            PlayerPrefs.SetInt("ForestQuestCoins", coins);
            PlayerPrefs.Save();
            ForestQuestBootstrap.ShowGameOver(coins);
            return;
        }

        if (player != null)
            player.ApplyRespawn(checkpoint);
    }

    public void CompleteLevel()
    {
        int best = PlayerPrefs.GetInt("ForestQuestBest", 0);
        if (coins > best)
        {
            PlayerPrefs.SetInt("ForestQuestBest", coins);
            PlayerPrefs.SetInt("ForestQuestCoins", coins);
            PlayerPrefs.Save();
        }

        ForestQuestBootstrap.ShowGameOver(coins);
    }

    private void UpdateUI()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateValues(coins, lives);
    }
}
