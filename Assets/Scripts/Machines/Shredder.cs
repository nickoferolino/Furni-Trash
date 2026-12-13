
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Shredder : MonoBehaviour
{
    [Header("Recycling Recipe List")]
    [SerializeField]
    private List<RecyclingRecipe> recyclingRecipeList = new();


    [Header("References")]
    [SerializeField] private GameObject player;
    [SerializeField] private SortedWasteInventory sortedWasteInventory;
    [SerializeField] private MaterialInventory materialInventory;


    [Header("Shredder UI Panel")]
    [SerializeField] private GameObject shredderPanel;
    [SerializeField] private TextMeshPro shredderInteractText;
    [SerializeField] private float interactionRange;


    [Header("Machine Status UI")]
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private GameObject progressBackground;
    [SerializeField] private Image progressFill;


    [Header("Status Colors")]
    [SerializeField]
    private Color idleTextColor =
        new Color32(117, 107, 89, 255);

    [SerializeField]
    private Color recyclingTextColor =
        new Color32(53, 75, 55, 255);

    [SerializeField]
    private Color recyclingFillColor =
        new Color32(168, 184, 154, 255);


    private int selectedRecipeIndex = 0;
    private int recyclingQuantity = 1;

    private bool isRecycling;


    public event Action OnRecyclingStateChanged;


    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        shredderPanel.SetActive(false);
        shredderInteractText.gameObject.SetActive(false);

        SetRecyclingState(false);
    }


    private void Update()
    {
        if (!IsCloseToShredder())
        {
            CloseShredderUI();
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenShredderUI();
        }
    }


    // MACHINE INTERACTION

    public void OpenShredderUI()
    {
        shredderPanel.SetActive(true);
    }


    public void CloseShredderUI()
    {
        if (!shredderPanel.activeSelf)
            return;

        ResetRecyclingQuantity();

        shredderPanel.SetActive(false);
    }


    private bool IsCloseToShredder()
    {
        if (player == null)
        {
            shredderInteractText.gameObject.SetActive(false);
            return false;
        }

        bool isClose = Vector2.Distance(
            player.transform.position,
            transform.position
        ) < interactionRange;

        shredderInteractText.gameObject.SetActive(isClose);

        return isClose;
    }


    // RECIPE SELECTION

    public RecyclingRecipe GetSelectedRecyclingRecipe()
    {
        if (recyclingRecipeList.Count == 0)
            return null;

        return recyclingRecipeList[selectedRecipeIndex];
    }


    public void SelectNextRecyclingRecipe()
    {
        if (recyclingRecipeList.Count == 0)
            return;

        selectedRecipeIndex++;

        if (selectedRecipeIndex >= recyclingRecipeList.Count)
        {
            selectedRecipeIndex = 0;
        }

        ResetRecyclingQuantity();
    }


    public void SelectPreviousRecyclingRecipe()
    {
        if (recyclingRecipeList.Count == 0)
            return;

        selectedRecipeIndex--;

        if (selectedRecipeIndex < 0)
        {
            selectedRecipeIndex = recyclingRecipeList.Count - 1;
        }

        ResetRecyclingQuantity();
    }


    // QUANTITY SELECTOR

    public int GetRecyclingQuantity()
    {
        return recyclingQuantity;
    }


    public void IncreaseRecyclingQuantity()
    {
        recyclingQuantity = Mathf.Min(recyclingQuantity + 1, 99);
    }


    public void DecreaseRecyclingQuantity()
    {
        recyclingQuantity = Mathf.Max(recyclingQuantity - 1, 1);
    }


    public void ResetRecyclingQuantity()
    {
        recyclingQuantity = 1;
    }


    // INVENTORY

    public int GetAvailableWaste(WasteType wasteType)
    {
        if (sortedWasteInventory == null)
            return 0;

        return sortedWasteInventory
            .GetTotalSortedValueByType(wasteType);
    }


    public int GetOutputMaterialQuantity(RecyclingRecipe recipe)
    {
        if (recipe == null || recipe.outputMaterial == null)
            return 0;

        return recyclingQuantity;
    }


    // CALCULATE ALL WASTE REQUIREMENTS

    public bool TryGetRequiredWaste(
        RecyclingRecipe recipe,
        out Dictionary<WasteType, int> requirements)
    {
        requirements = new();

        if (recipe == null ||
            recipe.outputMaterial == null ||
            recipe.requiredWaste == null ||
            recipe.requiredWaste.Count == 0)
        {
            return false;
        }

        foreach (var requirement in recipe.requiredWaste)
        {
            if (requirement == null ||
                requirement.quantityRequired <= 0)
            {
                return false;
            }

            if (!requirements.ContainsKey(requirement.wasteType))
            {
                requirements[requirement.wasteType] = 0;
            }

            requirements[requirement.wasteType] +=
                requirement.quantityRequired * recyclingQuantity;
        }

        return true;
    }


    // MACHINE STATE

    public bool IsRecycling()
    {
        return isRecycling;
    }


    private void SetRecyclingState(bool recycling)
    {
        isRecycling = recycling;

        if (isRecycling)
        {
            statusText.text = "Recycling...";
            statusText.color = recyclingTextColor;

            progressBackground.SetActive(true);

            progressFill.color = recyclingFillColor;
            progressFill.fillAmount = 0f;
        }
        else
        {
            statusText.text = "Idle";
            statusText.color = idleTextColor;

            progressFill.fillAmount = 0f;

            progressBackground.SetActive(false);
        }

        OnRecyclingStateChanged?.Invoke();
    }


    // RECYCLING VALIDATION

    public bool CanRecycle(RecyclingRecipe recipe)
    {
        if (isRecycling ||
            sortedWasteInventory == null ||
            materialInventory == null)
        {
            return false;
        }

        if (!TryGetRequiredWaste(recipe, out var requirements))
            return false;

        if (recipe.recyclingDuration <= 0f)
            return false;

        foreach (var requirement in requirements)
        {
            int available = GetAvailableWaste(requirement.Key);

            if (available < requirement.Value)
            {
                return false;
            }
        }

        return true;
    }


    // START RECYCLING ORDER

    public bool TryRecycleSelectedRecipe()
    {
        RecyclingRecipe recipe = GetSelectedRecyclingRecipe();

        if (isRecycling)
        {
            FeedbackEvents.ShowFeedback(
                "Machine is already recycling."
            );

            return false;
        }

        if (!CanRecycle(recipe))
        {
            FeedbackEvents.ShowFeedback(
                "Cannot start recycling."
            );

            return false;
        }

        if (!TryGetRequiredWaste(recipe, out var requirements))
            return false;


        int batchQuantity = recyclingQuantity;


        SetRecyclingState(true);


        bool removed = sortedWasteInventory
            .TryRemoveRequiredWaste(requirements);

        if (!removed)
        {
            SetRecyclingState(false);

            FeedbackEvents.ShowFeedback("Recycling failed.");

            return false;
        }


        StartCoroutine(
            RecyclingProcess(recipe, batchQuantity)
        );

        return true;
    }


    // RECYCLING PRODUCTION

    private IEnumerator RecyclingProcess(
        RecyclingRecipe recipe,
        int batchQuantity)
    {
        RawMaterialData outputMaterial =
            recipe.outputMaterial;

        float duration = recipe.recyclingDuration;


        try
        {
            for (int batch = 0; batch < batchQuantity; batch++)
            {
                float elapsedTime = 0f;

                progressFill.fillAmount = 0f;


                // PHASE 1: Process one material unit

                while (elapsedTime < duration)
                {
                    elapsedTime += Time.deltaTime;

                    progressFill.fillAmount = Mathf.Clamp01(
                        elapsedTime / duration
                    );

                    yield return null;
                }

                progressFill.fillAmount = 1f;


                // PHASE 2: Add one material to inventory

                materialInventory.AddMaterial(
                    outputMaterial,
                    1
                );


                // Record one completed recycling cycle

                RecycleEvents.AnnounceWasteRecycled(recipe);


                // Continue with the next recycling cycle.
            }

            FeedbackEvents.ShowFeedback(
                $"Recycled {batchQuantity}x " +
                $"{outputMaterial.materialName}!"
            );
        }
        finally
        {
            SetRecyclingState(false);
        }
    }
}
