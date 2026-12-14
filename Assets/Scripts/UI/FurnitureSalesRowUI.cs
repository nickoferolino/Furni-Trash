using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FurnitureSalesRowUI : MonoBehaviour
{
    [Header("Furniture Information")]

    [SerializeField] private Image furnitureImage;

    [SerializeField] private TMP_Text furnitureNameText;


    [Header("Sales Information")]

    [SerializeField] private TMP_Text quantityText;

    [SerializeField] private TMP_Text averagePriceText;

    [SerializeField] private TMP_Text subtotalText;


    [Header("Appearance")]

    [SerializeField] private Image rowBackground;


    public void Initialize(
        DailyFurnitureSales furnitureSale,
        Color backgroundColor)
    {
        if (furnitureSale == null ||
            furnitureSale.furnitureData == null)
        {
            return;
        }

        FurnitureData furnitureData =
            furnitureSale.furnitureData;


        furnitureImage.sprite =
            furnitureData.furnitureSprite;

        furnitureImage.preserveAspect = true;


        furnitureNameText.text =
            furnitureData.furnitureName;


        quantityText.text =
            furnitureSale.quantitySold.ToString();


        averagePriceText.text =
            furnitureSale.GetAverageSellingPrice()
            .ToString("0.##");


        subtotalText.text =
            furnitureSale.totalSales.ToString("N0");


        rowBackground.color = backgroundColor;
    }
}