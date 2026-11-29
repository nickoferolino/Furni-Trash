using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecordsTotalSortedRow : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image wasteImage;
    [SerializeField] private TextMeshProUGUI wasteTypeText;
    [SerializeField] private TextMeshProUGUI wasteCountText;

    public void Initialize(Sprite sprite, WasteType type, int quantity)
    {
        wasteImage.sprite = sprite;
        wasteTypeText.text = type.ToString();
        wasteCountText.text = quantity.ToString();
    }

    public void UpdateQuantity(int quantity)
    {
        wasteCountText.text = quantity.ToString();
    }
}