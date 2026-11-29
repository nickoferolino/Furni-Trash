using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RequiredMaterialSlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image materialImage;
    [SerializeField] private TextMeshProUGUI materialNameText;
    [SerializeField] private TextMeshProUGUI materialQuantityText;

    [Header("Colors")]
    [SerializeField]
    private Color sufficientColor =
        new Color32(84, 118, 91, 255);

    [SerializeField]
    private Color insufficientColor =
        new Color32(179, 76, 60, 255);


    public void Initialize(
        RawMaterialData material,
        int available,
        int required)
    {
        materialImage.sprite = material.materialSprite;
        materialNameText.text = material.materialName;

        UpdateQuantity(available, required);
    }


    public void UpdateQuantity(int available, int required)
    {
        materialQuantityText.text = $"{available} / {required}";

        materialQuantityText.color =
            available >= required
            ? sufficientColor
            : insufficientColor;
    }
}