using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayTimeUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DayTimeManager dayTimeManager;
    [SerializeField] private GameManager gameManager;

    [Header("UI")]
    [SerializeField] private TMP_Text clockText;
    [SerializeField] private TMP_Text weekdayText;
    [SerializeField] private TMP_Text dayPhaseText;
    [SerializeField] private Button openStoreButton;
    [SerializeField] private TMP_Text dayText;
    [Header("Phase Background")]
    [SerializeField] private Image dayPhaseBackground;

    [Header("Phase Colors")]
    [SerializeField]
    private Color preparationColor =
        new Color32(221, 189, 131, 255);

    [SerializeField]
    private Color storeOpenColor =
        new Color32(142, 175, 118, 255);

    [SerializeField]
    private Color storeClosedColor =
        new Color32(180, 178, 167, 255);


    private void OnEnable()
    {
        dayTimeManager.OnTimeChanged += UpdateClock;

        dayTimeManager.OnPhaseChanged += UpdatePhase;

        dayTimeManager.OnNewDayStarted += UpdateCalendar;

        UpdateClock();
        UpdateCalendar();

        UpdatePhase(dayTimeManager.GetCurrentPhase());
    }


    private void OnDisable()
    {
        dayTimeManager.OnTimeChanged -= UpdateClock;

        dayTimeManager.OnPhaseChanged -= UpdatePhase;

        dayTimeManager.OnNewDayStarted -= UpdateCalendar;
    }




    private void UpdateClock()
    {
        clockText.text = dayTimeManager.GetFormattedTime();
    }


    private void UpdateCalendar()
    {
        dayText.text = $"DAY {gameManager.GetCurrentDay()}";

        weekdayText.text = dayTimeManager
            .GetDayOfWeek()
            .ToString()
            .Substring(0, 3)
            .ToUpperInvariant();
    }


    private void UpdatePhase(DayPhase phase)
    {
        switch (phase)
        {
            case DayPhase.Preparation:

                dayPhaseText.text = "PREPARATION";
                dayPhaseBackground.color = preparationColor;

                break;


            case DayPhase.StoreOpen:

                dayPhaseText.text = "STORE OPEN";
                dayPhaseBackground.color = storeOpenColor;

                break;


            case DayPhase.Closing:

                dayPhaseText.text = "STORE CLOSED";
                dayPhaseBackground.color = storeClosedColor;

                break;
        }

        openStoreButton.gameObject.SetActive(
            phase == DayPhase.Preparation
        );
    }
}