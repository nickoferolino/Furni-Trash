using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [Header("Shop Display Slots")]
    [SerializeField]
    private List<FurnitureDisplaySlot> displaySlots = new();


    public bool TryFindDisplaySlot(
        Customer customer,
        out FurnitureDisplaySlot selectedSlot,
        HashSet<FurnitureDisplaySlot> excludedSlots = null)
    {
        selectedSlot = null;

        if (customer == null)
            return false;

        List<FurnitureDisplaySlot> availableSlots = new();


        foreach (FurnitureDisplaySlot slot in displaySlots)
        {
            if (slot == null)
                continue;


            if (excludedSlots != null &&
                excludedSlots.Contains(slot))
            {
                continue;
            }


            if (slot.IsAvailableForBrowsing())
            {
                availableSlots.Add(slot);
            }
        }


        if (availableSlots.Count == 0)
            return false;


        int randomIndex = Random.Range(
            0,
            availableSlots.Count
        );

        FurnitureDisplaySlot chosenSlot =
            availableSlots[randomIndex];


        if (!chosenSlot.TryStartBrowsing(customer))
            return false;


        selectedSlot = chosenSlot;

        return true;
    }
}