using UnityEngine;

public class DisplaySlotUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private FurnitureDisplaySlot displaySlot;

    [SerializeField]
    private GameObject reservedIndicator;


    private void Awake()
    {
        if (displaySlot == null)
        {
            displaySlot =
                GetComponentInParent<FurnitureDisplaySlot>();
        }
    }


    private void OnEnable()
    {
        if (displaySlot == null)
            return;

        displaySlot.OnReservationChanged +=
            UpdateReservationUI;

        UpdateReservationUI();
    }


    private void OnDisable()
    {
        if (displaySlot == null)
            return;

        displaySlot.OnReservationChanged -=
            UpdateReservationUI;
    }


    private void UpdateReservationUI()
    {
        reservedIndicator.SetActive(
            displaySlot.IsReservationConfirmed()
        );
    }
}