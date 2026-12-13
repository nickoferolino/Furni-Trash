using UnityEngine;
using UnityEngine.UI;

public class TruckStatusUI : MonoBehaviour
{
    [Header("Truck Reference")]
    [SerializeField] private DumpTruck dumpTruck;

    [Header("Waiting Indicator")]
    [SerializeField] private GameObject waitingIndicator;

    [Header("Assistance Progress")]
    [SerializeField] private GameObject assistanceProgress;
    [SerializeField] private Image assistanceFill;

    [Header("Patience Progress")]
    [SerializeField] private GameObject patienceProgress;
    [SerializeField] private Image patienceFill;

    [Header("Unloading Progress")]
    [SerializeField] private GameObject unloadingProgress;
    [SerializeField] private Image unloadingFill;

    [Header("Patience Colors")]
    [SerializeField]
    private Color normalPatienceColor =
        new Color32(142, 175, 118, 255);

    [SerializeField]
    private Color warningPatienceColor =
        new Color32(221, 189, 131, 255);

    [SerializeField]
    private Color criticalPatienceColor =
        new Color32(179, 76, 60, 255);


    private void Awake()
    {
        if (dumpTruck == null)
        {
            dumpTruck = GetComponentInParent<DumpTruck>();
        }

        HideAllIndicators();
    }


    private void LateUpdate()
    {
        if (dumpTruck == null)
            return;

        UpdateIndicators();
    }


    private void UpdateIndicators()
    {
        bool isWaiting =
            dumpTruck.IsWaitingForAssistance();

        bool isAssisting =
            dumpTruck.IsBeingAssisted();

        bool isUnloading =
            dumpTruck.IsUnloading();


        waitingIndicator.SetActive(
            isWaiting && !isAssisting
        );


        assistanceProgress.SetActive(isAssisting);

        assistanceFill.fillAmount = isAssisting
            ? dumpTruck.GetAssistanceProgress()
            : 0f;


        patienceProgress.SetActive(isWaiting);

        if (isWaiting)
        {
            UpdatePatienceProgress();
        }
        else
        {
            patienceFill.fillAmount = 0f;
        }


        unloadingProgress.SetActive(isUnloading);

        unloadingFill.fillAmount = isUnloading
            ? dumpTruck.GetUnloadingProgress()
            : 0f;
    }


    private void UpdatePatienceProgress()
    {
        float progress =
            dumpTruck.GetPatienceProgress();

        patienceFill.fillAmount = progress;

        if (progress <= 0.25f)
        {
            patienceFill.color =
                criticalPatienceColor;
        }
        else if (progress <= 0.5f)
        {
            patienceFill.color =
                warningPatienceColor;
        }
        else
        {
            patienceFill.color =
                normalPatienceColor;
        }
    }


    private void HideAllIndicators()
    {
        waitingIndicator.SetActive(false);
        assistanceProgress.SetActive(false);
        patienceProgress.SetActive(false);
        unloadingProgress.SetActive(false);

        assistanceFill.fillAmount = 0f;
        patienceFill.fillAmount = 0f;
        unloadingFill.fillAmount = 0f;
    }
}