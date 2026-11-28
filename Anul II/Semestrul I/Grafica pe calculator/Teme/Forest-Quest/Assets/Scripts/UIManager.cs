using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private Text coinText;
    [SerializeField] private Text livesText;

    private void Awake()
    {
        Instance = this;
    }

    public void UpdateValues(int coins, int lives)
    {
        if (coinText != null)
            coinText.text = "Monede: " + coins;

        if (livesText != null)
            livesText.text = "Vieti: " + lives;
    }

    public void SetTexts(Text coins, Text lives)
    {
        coinText = coins;
        livesText = lives;
    }
}
