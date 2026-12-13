
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public enum MachineState
{
    Idle,
    Crafting,
    WaitingForOutput
}


public class CraftingMachine : MonoBehaviour
{
    [Header("Crafting Recipes")]
    [SerializeField]
    private List<CraftingRecipe> craftingRecipeList = new();


    [Header("References")]
    [SerializeField] private GameObject player;

    [SerializeField]
    private MaterialInventory recycledMaterialsInventory;

    [SerializeField] private FurnitureOutput furnitureOutput;


    [Header("Machine UI")]
    [SerializeField] private GameObject machineUIPanel;

    [SerializeField] private TextMeshPro interactionText;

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
    private Color craftingTextColor =
        new Color32(128, 107, 74, 255);

    [SerializeField]
    private Color readyTextColor =
        new Color32(84, 118, 91, 255);

    [SerializeField]
    private Color craftingFillColor =
        new Color32(221, 189, 131, 255);

    [SerializeField]
    private Color readyFillColor =
        new Color32(142, 175, 118, 255);


    private int selectedRecipeIndex = 0;

    private int craftingQuantity = 1;

    private bool isCrafting;

    private MachineState currentState = MachineState.Idle;


    public event Action OnCraftingStateChanged;


    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        machineUIPanel.SetActive(false);

        interactionText.gameObject.SetActive(false);

        SetMachineState(MachineState.Idle);
    }


    private void OnEnable()
    {
        if (furnitureOutput != null)
        {
            furnitureOutput.OnOutputChanged += HandleOutputChanged;
        }
    }


    private void OnDisable()
    {
        if (furnitureOutput != null)
        {
            furnitureOutput.OnOutputChanged -= HandleOutputChanged;
        }
    }


    private void Update()
    {
        if (!IsCloseToMachine())
        {
            CloseMachineUI();
            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenMachineUI();
        }
    }


    // MACHINE INTERACTION

    public void OpenMachineUI()
    {
        machineUIPanel.SetActive(true);
    }


    public void CloseMachineUI()
    {
        if (!machineUIPanel.activeSelf)
            return;

        ResetCraftingQuantity();

        machineUIPanel.SetActive(false);
    }


    private bool IsCloseToMachine()
    {
        if (player == null)
        {
            interactionText.gameObject.SetActive(false);
            return false;
        }

        bool isClose = Vector2.Distance(
            player.transform.position,
            transform.position
        ) < interactionRange;

        interactionText.gameObject.SetActive(isClose);

        return isClose;
    }


    // RECIPE SELECTION

    public CraftingRecipe GetSelectedCraftingRecipe()
    {
        if (craftingRecipeList.Count == 0)
            return null;

        return craftingRecipeList[selectedRecipeIndex];
    }


    public void SelectNextCraftingRecipe()
    {
        if (craftingRecipeList.Count == 0)
            return;

        selectedRecipeIndex++;

        if (selectedRecipeIndex >= craftingRecipeList.Count)
        {
            selectedRecipeIndex = 0;
        }

        ResetCraftingQuantity();
    }


    public void SelectPreviousCraftingRecipe()
    {
        if (craftingRecipeList.Count == 0)
            return;

        selectedRecipeIndex--;

        if (selectedRecipeIndex < 0)
        {
            selectedRecipeIndex = craftingRecipeList.Count - 1;
        }

        ResetCraftingQuantity();
    }


    // QUANTITY SELECTION

    public int GetCraftingQuantity()
    {
        return craftingQuantity;
    }


    public void IncreaseCraftingQuantity()
    {
        craftingQuantity = Mathf.Min(craftingQuantity + 1, 99);
    }


    public void DecreaseCraftingQuantity()
    {
        craftingQuantity = Mathf.Max(craftingQuantity - 1, 1);
    }


    public void ResetCraftingQuantity()
    {
        craftingQuantity = 1;
    }


    // MATERIAL INVENTORY

    public int GetAvailableMaterial(RawMaterialData material)
    {
        if (recycledMaterialsInventory == null ||
            material == null)
        {
            return 0;
        }

        return recycledMaterialsInventory.GetMaterialCount(material);
    }


    public bool TryGetRequiredMaterials(
        CraftingRecipe recipe,
        out Dictionary<RawMaterialData, int> requirements)
    {
        requirements = new();

        if (recipe == null ||
            recipe.outputFurniture == null ||
            recipe.requiredMaterials == null ||
            recipe.requiredMaterials.Count == 0)
        {
            return false;
        }

        foreach (var requirement in recipe.requiredMaterials)
        {
            if (requirement == null ||
                requirement.material == null ||
                requirement.quantityRequired <= 0)
            {
                return false;
            }

            if (!requirements.ContainsKey(requirement.material))
            {
                requirements[requirement.material] = 0;
            }

            requirements[requirement.material] +=
                requirement.quantityRequired * craftingQuantity;
        }

        return true;
    }


    // MACHINE STATE

    public MachineState GetMachineState()
    {
        return currentState;
    }


    public bool IsCrafting()
    {
        return isCrafting;
    }


    private void SetMachineState(MachineState state)
    {
        currentState = state;

        switch (currentState)
        {
            case MachineState.Idle:

                statusText.text = "Idle";
                statusText.color = idleTextColor;

                progressBackground.SetActive(false);
                progressFill.fillAmount = 0f;

                break;


            case MachineState.Crafting:

                statusText.text = "Crafting...";
                statusText.color = craftingTextColor;

                progressBackground.SetActive(true);
                progressFill.color = craftingFillColor;
                progressFill.fillAmount = 0f;

                break;


            case MachineState.WaitingForOutput:

                statusText.text = "Ready!";
                statusText.color = readyTextColor;

                progressBackground.SetActive(true);
                progressFill.color = readyFillColor;
                progressFill.fillAmount = 1f;

                break;
        }

        OnCraftingStateChanged?.Invoke();
    }


    private void HandleOutputChanged()
    {
        OnCraftingStateChanged?.Invoke();
    }


    public bool IsOutputOccupied()
    {
        return furnitureOutput != null &&
               furnitureOutput.IsOutputOccupied();
    }


    // CRAFTING VALIDATION

    public bool CanCraft(CraftingRecipe recipe)
    {
        if (isCrafting ||
            currentState != MachineState.Idle ||
            recycledMaterialsInventory == null ||
            furnitureOutput == null ||
            !furnitureOutput.IsConfigured() ||
            furnitureOutput.IsOutputOccupied())
        {
            return false;
        }

        if (!TryGetRequiredMaterials(
            recipe, out var requirements))
        {
            return false;
        }

        if (recipe.craftingDuration <= 0f)
            return false;


        foreach (var requirement in requirements)
        {
            int available =
                GetAvailableMaterial(requirement.Key);

            if (available < requirement.Value)
            {
                return false;
            }
        }

        return true;
    }


    // START CRAFTING ORDER

    public bool TryCraftSelectedRecipe()
    {
        CraftingRecipe recipe =
            GetSelectedCraftingRecipe();

        if (!CanCraft(recipe))
        {
            FeedbackEvents.ShowFeedback(
                "Cannot start crafting."
            );

            return false;
        }

        if (!TryGetRequiredMaterials(
            recipe, out var requirements))
        {
            return false;
        }

        int batchQuantity = craftingQuantity;

        Dictionary<RawMaterialData, int>
            removedMaterials = new();

        isCrafting = true;


        foreach (var requirement in requirements)
        {
            bool removed =
                recycledMaterialsInventory.TryRemoveMaterial(
                    requirement.Key,
                    requirement.Value
                );

            if (!removed)
            {
                foreach (var entry in removedMaterials)
                {
                    recycledMaterialsInventory.AddMaterial(
                        entry.Key,
                        entry.Value
                    );
                }

                isCrafting = false;

                SetMachineState(MachineState.Idle);

                FeedbackEvents.ShowFeedback(
                    "Crafting failed."
                );

                return false;
            }

            removedMaterials.Add(
                requirement.Key,
                requirement.Value
            );
        }


        StartCoroutine(
            CraftingProcess(recipe, batchQuantity)
        );

        return true;
    }


    // CRAFTING PRODUCTION

    private IEnumerator CraftingProcess(
        CraftingRecipe recipe,
        int batchQuantity)
    {
        FurnitureData outputFurniture =
            recipe.outputFurniture;

        float duration = recipe.craftingDuration;


        for (int batch = 0; batch < batchQuantity; batch++)
        {
            SetMachineState(MachineState.Crafting);

            float elapsedTime = 0f;


            // PHASE 1: Manufacture one furniture

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;

                progressFill.fillAmount = Mathf.Clamp01(
                    elapsedTime / duration
                );

                yield return null;
            }

            progressFill.fillAmount = 1f;


            // Record one completed furniture

            CraftingEvents.AnnounceFurnitureCrafted(recipe);


            // PHASE 2: Release the completed furniture

            while (!furnitureOutput.TrySpawnFurniture(
                outputFurniture))
            {
                SetMachineState(
                    MachineState.WaitingForOutput
                );

                yield return new WaitUntil(
                    () => !furnitureOutput.IsOutputOccupied()
                          && furnitureOutput.IsConfigured()
                );
            }


            // Continue with the next crafting cycle.
        }


        // PHASE 3: All crafting cycles are completed

        isCrafting = false;

        SetMachineState(MachineState.Idle);

        FeedbackEvents.ShowFeedback(
            "Crafting completed!"
        );
    }
}
