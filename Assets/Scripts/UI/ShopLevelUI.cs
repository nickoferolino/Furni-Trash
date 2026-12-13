using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopLevelUI : MonoBehaviour
{
    [Header("References")]

    [SerializeField]
    private ShopProgressionManager shopProgressionManager;


    [Header("UI")]

    [SerializeField]
    private TMP_Text levelText;

    [SerializeField]
    private TMP_Text xpText;

    [SerializeField]
    private Image xpBarFill;


    private void OnEnable()
    {
        if (shopProgressionManager == null)
            return;


        shopProgressionManager.OnExperienceChanged +=
            UpdateUI;


        UpdateUI();
    }


    private void OnDisable()
    {
        if (shopProgressionManager == null)
            return;


        shopProgressionManager.OnExperienceChanged -=
            UpdateUI;
    }


    private void UpdateUI()
    {
        int currentLevel =
            shopProgressionManager.GetCurrentLevel();


        levelText.text =
            $"SHOP LEVEL {currentLevel}";


        xpBarFill.fillAmount =
            shopProgressionManager.GetLevelProgress();


        if (shopProgressionManager.HasReachedMaxLevel())
        {
            xpText.text = "MAX LEVEL";

            return;
        }


        int currentXP =
            shopProgressionManager.GetCurrentXP();


        int requiredXP =
            shopProgressionManager
                .GetXPRequiredForNextLevel();


        xpText.text =
            $"{currentXP} / {requiredXP} XP";
    }
}