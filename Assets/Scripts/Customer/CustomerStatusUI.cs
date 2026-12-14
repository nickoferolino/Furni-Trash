
using UnityEngine;
using UnityEngine.UI;

public class CustomerStatusUI : MonoBehaviour
{
    [Header("Customer Reference")]
    [SerializeField] private Customer customer;

    [Header("Waiting Indicator")]
    [SerializeField] private GameObject waitingIndicator;

    [Header("Assistance Progress")]
    [SerializeField] private GameObject assistanceProgress;
    [SerializeField] private Image assistanceFill;

    [Header("Patience Progress")]
    [SerializeField] private GameObject patienceProgress;
    [SerializeField] private Image patienceFill;

    [Header("Waiting Animation")]
    [SerializeField] private Image waitingIcon;
    [SerializeField] private Sprite[] waitingFrames;
    [SerializeField] private float frameDuration = 0.2f;

    [Header("Patience Icons")]
    [SerializeField] private Sprite warningIcon;
    [SerializeField] private Sprite criticalIcon;

    [Header("Queue Full Indicator")]
    [SerializeField] private GameObject queueFullIndicator;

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
        if (customer == null)
        {
            customer = GetComponentInParent<Customer>();
        }

        HideAllIndicators();
    }


    private void LateUpdate()
    {
        if (customer == null)
            return;

        UpdateIndicators();
    }


    private void AnimateWaitingIndicator()
    {
        if (waitingIcon == null)
            return;

        float patience = customer.ShouldShowPatience()
            ? customer.GetPatienceProgress()
            : 1f;

        if (patience <= 0.25f && criticalIcon != null)
        {
            waitingIcon.sprite = criticalIcon;
            return;
        }

        if (patience <= 0.5f && warningIcon != null)
        {
            waitingIcon.sprite = warningIcon;
            return;
        }

        if (waitingFrames == null ||
            waitingFrames.Length == 0 ||
            frameDuration <= 0f)
            return;

        int frame = Mathf.FloorToInt(
            Time.time / frameDuration
        ) % waitingFrames.Length;

        waitingIcon.sprite = waitingFrames[frame];
    }

    private void UpdateIndicators()
    {
        bool isWaiting =
            customer.IsWaitingForAssistance();

        bool isAssisting =
            customer.IsBeingAssisted();

        bool isWaitingForQueue =
            customer.IsWaitingForQueue();


        // Waiting for assistance.

        bool showWaiting =
            isWaiting && !isAssisting;

        waitingIndicator.SetActive(showWaiting);

        if (showWaiting)
        {
            AnimateWaitingIndicator();
        }


        // Circular assistance progress.

        assistanceProgress.SetActive(isAssisting);

        assistanceFill.fillAmount = isAssisting
            ? customer.GetAssistanceProgress()
            : 0f;


        // Waiting for an available queue position.

        if (queueFullIndicator != null)
        {
            queueFullIndicator.SetActive(
                isWaitingForQueue
            );
        }


        // Shared patience indicator.

        bool showPatience =
            customer.ShouldShowPatience();

        patienceProgress.SetActive(showPatience);

        if (showPatience)
        {
            UpdatePatienceProgress();
        }
        else
        {
            patienceFill.fillAmount = 0f;
        }
    }


    private void UpdatePatienceProgress()
    {
        float progress =
            customer.GetPatienceProgress();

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

        assistanceFill.fillAmount = 0f;

        patienceFill.fillAmount = 0f;

        if (queueFullIndicator != null)
        {
            queueFullIndicator.SetActive(false);
        }
    }
}
