using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SalesPageUI : MonoBehaviour
{
    [Header("Sales List")]

    [SerializeField]
    private Transform salesContent;

    [SerializeField]
    private FurnitureSalesRowUI furnitureSalesRowPrefab;

    [SerializeField]
    private ScrollRect salesScrollRect;

    [SerializeField]
    private GameObject emptySalesText;


    [Header("Sales Summary")]

    [SerializeField]
    private TMP_Text totalSoldText;

    [SerializeField]
    private TMP_Text totalRevenueText;


    [Header("Row Colors")]

    [SerializeField]
    private Color primaryRowColor;

    [SerializeField]
    private Color secondaryRowColor;


    public void DisplaySales(DailyStats dailyStats)
    {
        if (dailyStats == null)
            return;


        ClearSalesRows();


        int rowIndex = 0;


        if (dailyStats.furnitureSales != null)
        {
            foreach (DailyFurnitureSales furnitureSale
                     in dailyStats.furnitureSales)
            {
                if (furnitureSale == null ||
                    furnitureSale.furnitureData == null ||
                    furnitureSale.quantitySold <= 0)
                {
                    continue;
                }


                FurnitureSalesRowUI newRow =
                    Instantiate(
                        furnitureSalesRowPrefab,
                        salesContent
                    );


                Color rowColor =
                    rowIndex % 2 == 0
                    ? primaryRowColor
                    : secondaryRowColor;


                newRow.Initialize(
                    furnitureSale,
                    rowColor
                );


                rowIndex++;
            }
        }


        emptySalesText.SetActive(rowIndex == 0);


        totalSoldText.text =
            dailyStats.totalFurnitureSold.ToString();


        totalRevenueText.text =
            dailyStats.totalSalesRevenue.ToString("N0");


        Canvas.ForceUpdateCanvases();

        salesScrollRect.verticalNormalizedPosition = 1f;
    }


    private void ClearSalesRows()
    {
        for (int i = salesContent.childCount - 1;
             i >= 0;
             i--)
        {
            GameObject row =
                salesContent.GetChild(i).gameObject;

            row.SetActive(false);

            Destroy(row);
        }
    }
}