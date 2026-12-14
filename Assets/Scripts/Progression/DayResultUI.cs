using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayResultUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DayTimeManager dayTimeManager;

    [Header("Main Panel")]
    [SerializeField] private GameObject dayResultPanel;
    [SerializeField] private TMP_Text dayTitleText;
    [SerializeField] private TMP_Text weekdayText;

    [Header("Pages")]
    [SerializeField] private GameObject[] pages;

    [Header("Tab Buttons")]
    [SerializeField] private Button[] tabButtons;

    [Header("Tab Colors")]
    [SerializeField] private Color activeTabColor;
    [SerializeField] private Color inactiveTabColor;
    [Header("Page Controllers")]

    [SerializeField]
    private SalesPageUI salesPageUI;

    [Header("Navigation")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonText;
    [SerializeField] private TMP_Text pageNumberText;

    [Header("Runtime Information")]
    [SerializeField] private int currentPageIndex;

    private DayResult currentResult;


    private void OnEnable()
    {
        dayTimeManager.OnDayCompleted += Open;

        backButton.onClick.AddListener(PreviousPage);
        nextButton.onClick.AddListener(NextPage);
    }


    private void OnDisable()
    {
        dayTimeManager.OnDayCompleted -= Open;

        backButton.onClick.RemoveListener(PreviousPage);
        nextButton.onClick.RemoveListener(NextPage);
    }


    private void Start()
    {
        dayResultPanel.SetActive(false);
    }


    // OPEN DAY RESULT

    public void Open(DayResult result)
    {
        if (result == null)
            return;

        currentResult = result;
        currentPageIndex = 0;

        dayTitleText.text =
            $"DAY {result.dayNumber} COMPLETE!";

        int dayIndex =
            (Mathf.Max(1, result.dayNumber) - 1) % 7;

        DayOfWeek weekday =
            (DayOfWeek)((dayIndex + 1) % 7);

        weekdayText.text =
            $"{weekday} - Daily Report";

        dayResultPanel.SetActive(true);

        UpdatePage();
        salesPageUI.DisplaySales(result.dailyStats);
    }


    // PAGE NAVIGATION

    public void NextPage()
    {
        if (currentResult == null)
            return;

        if (currentPageIndex >= pages.Length - 1)
        {
            ContinueToNextDay();
            return;
        }

        currentPageIndex++;

        UpdatePage();
    }


    public void PreviousPage()
    {
        if (currentPageIndex <= 0)
            return;

        currentPageIndex--;

        UpdatePage();
    }


    public void ShowPage(int pageIndex)
    {
        if (currentResult == null)
            return;

        if (pageIndex < 0 || pageIndex >= pages.Length)
            return;

        currentPageIndex = pageIndex;

        UpdatePage();
    }


    // UPDATE UI

    private void UpdatePage()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == currentPageIndex);
        }

        for (int i = 0; i < tabButtons.Length; i++)
        {
            tabButtons[i].image.color =
                i == currentPageIndex
                ? activeTabColor
                : inactiveTabColor;
        }

        backButton.interactable =
            currentPageIndex > 0;

        bool isLastPage =
            currentPageIndex == pages.Length - 1;

        nextButtonText.text =
            isLastPage ? "NEXT DAY" : "NEXT";

        pageNumberText.text =
            $"{currentPageIndex + 1} / {pages.Length}";
    }


    // NEXT DAY

    private void ContinueToNextDay()
    {
        if (!dayTimeManager.IsDayCompleted())
            return;

        currentResult = null;

        dayResultPanel.SetActive(false);

        dayTimeManager.ContinueToNextDay();
    }


    public DayResult GetCurrentResult()
    {
        return currentResult;
    }
}