using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RequiredWasteSlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image wasteImage;
    [SerializeField] private TextMeshProUGUI wasteNameText;
    [SerializeField] private TextMeshProUGUI wasteQuantityText;

    [Header("Color References")]
    [SerializeField]
    private Color sufficientColor =
        new Color32(84, 118, 91, 255);

    [SerializeField]
    private Color insufficientColor =
        new Color32(179, 76, 60, 255);


    public void Initialize(
        Sprite sprite,
        WasteType wasteType,
        int available,
        int required)
    {
        wasteImage.sprite = sprite;
        wasteImage.enabled = sprite != null;

        wasteNameText.text = wasteType.ToString();

        UpdateQuantityUI(available, required);
    }


    public void UpdateQuantityUI(int available, int required)
    {
        wasteQuantityText.text = $"{available} / {required}";

        wasteQuantityText.color =
            available >= required
                ? sufficientColor
                : insufficientColor;
    }
}