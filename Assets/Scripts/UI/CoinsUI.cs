using TMPro;
using UnityEngine;

public class CoinsUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [SerializeField] private TextMeshProUGUI coinsText;


    private void OnEnable()
    {
        gameManager.OnCoinsChanged += UpdateCoinsUI;

        UpdateCoinsUI(
            gameManager.GetTotalCoins()
        );
    }


    private void OnDisable()
    {
        gameManager.OnCoinsChanged -= UpdateCoinsUI;
    }


    private void UpdateCoinsUI(int amount)
    {
        coinsText.text = amount.ToString("N0");
    }
}