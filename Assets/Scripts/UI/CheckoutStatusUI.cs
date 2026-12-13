using UnityEngine;
using UnityEngine.UI;

public class CheckoutStatusUI : MonoBehaviour
{
    [Header("Checkout Reference")]
    [SerializeField]
    private CheckoutCounter checkoutCounter;


    [Header("Waiting Indicator")]
    [SerializeField]
    private GameObject waitingIndicator;


    [Header("Payment Progress")]
    [SerializeField]
    private GameObject paymentProgress;

    [SerializeField]
    private Image paymentFill;


    private void Awake()
    {
        if (checkoutCounter == null)
        {
            checkoutCounter =
                GetComponentInParent<CheckoutCounter>();
        }

        waitingIndicator.SetActive(false);

        paymentProgress.SetActive(false);

        paymentFill.fillAmount = 0f;
    }


    private void LateUpdate()
    {
        if (checkoutCounter == null)
            return;

        UpdateIndicators();
    }


    private void UpdateIndicators()
    {
        bool customerReady =
            checkoutCounter.HasCustomerReadyForPayment();

        bool isProcessing =
            checkoutCounter.IsProcessingPayment();


        waitingIndicator.SetActive(
            customerReady && !isProcessing
        );


        paymentProgress.SetActive(isProcessing);


        paymentFill.fillAmount = isProcessing
            ? checkoutCounter.GetPaymentProgress()
            : 0f;
    }
}