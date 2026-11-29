
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecycledMaterialsRow : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image recycleMaterialImage;
    [SerializeField] private TextMeshProUGUI recycleMaterialName;
    [SerializeField] private TextMeshProUGUI recycleMaterialCount;

    public void Initialize(RawMaterialData materialData, int quantity)
    {
        if (materialData == null)
            return;

        recycleMaterialImage.sprite = materialData.materialSprite;
        recycleMaterialName.text = materialData.materialName;
        recycleMaterialCount.text = quantity.ToString();
    }

    public void UpdateQuantity(int quantity)
    {
        recycleMaterialCount.text = quantity.ToString();
    }
}
