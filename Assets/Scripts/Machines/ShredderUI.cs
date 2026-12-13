using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShredderUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Shredder shredder;

    [Header("Selection Panel")]
    [SerializeField] private Image recipeImage;
    [SerializeField] private TextMeshProUGUI recyclingRecipeName;

    [Header("Selection Buttons")]
    [SerializeField] private Button previousRecipeButton;
    [SerializeField] private Button nextRecipeButton;

    [Header("Required Waste")]
    [SerializeField] private RequiredWasteSlotUI wasteSlotPrefab;
    [SerializeField] private Transform requiredWasteContainer;

    [Header("Output Quantity")]
    [SerializeField] private TextMeshProUGUI outputQuantityText;

    [Header("Quantity Selector")]
    [SerializeField] private Button decreaseBtn;
    [SerializeField] private Button increaseBtn;
    [SerializeField] private TextMeshProUGUI quantityText;

    [Header("Recycling Button")]
    [SerializeField] private Button recycleButton;
    [SerializeField] private TextMeshProUGUI recycleButtonText;

    [Header("Close Button")]
    [SerializeField] private Button closeBtn;


    private Dictionary<WasteType, RequiredWasteSlotUI>
        wasteSlots = new();


    private void OnEnable()
    {
        WasteEvents.OnWasteStockChanged += HandleWasteStockChanged;

        shredder.OnRecyclingStateChanged += UpdateStockUI;

        previousRecipeButton.onClick.AddListener(
            OnPreviousRecipeClicked);

        nextRecipeButton.onClick.AddListener(
            OnNextRecipeClicked);

        decreaseBtn.onClick.AddListener(OnDecreaseClicked);
        increaseBtn.onClick.AddListener(OnIncreaseClicked);

        recycleButton.onClick.AddListener(OnRecycleClicked);
        closeBtn.onClick.AddListener(OnCloseClicked);

        UpdateRecipeUI();
    }


    private void OnDisable()
    {
        WasteEvents.OnWasteStockChanged -= HandleWasteStockChanged;

        shredder.OnRecyclingStateChanged -= UpdateStockUI;

        previousRecipeButton.onClick.RemoveListener(
            OnPreviousRecipeClicked);

        nextRecipeButton.onClick.RemoveListener(
            OnNextRecipeClicked);

        decreaseBtn.onClick.RemoveListener(OnDecreaseClicked);
        increaseBtn.onClick.RemoveListener(OnIncreaseClicked);

        recycleButton.onClick.RemoveListener(OnRecycleClicked);
        closeBtn.onClick.RemoveListener(OnCloseClicked);
    }


    // BUTTON HANDLERS

    private void OnPreviousRecipeClicked()
    {
        shredder.SelectPreviousRecyclingRecipe();

        UpdateRecipeUI();
    }


    private void OnNextRecipeClicked()
    {
        shredder.SelectNextRecyclingRecipe();

        UpdateRecipeUI();
    }


    private void OnDecreaseClicked()
    {
        shredder.DecreaseRecyclingQuantity();

        UpdateStockUI();
    }


    private void OnIncreaseClicked()
    {
        shredder.IncreaseRecyclingQuantity();

        UpdateStockUI();
    }


    private void OnRecycleClicked()
    {
        shredder.TryRecycleSelectedRecipe();

        UpdateStockUI();
    }


    private void OnCloseClicked()
    {
        shredder.CloseShredderUI();
    }


    // EVENT HANDLER

    private void HandleWasteStockChanged(WasteType wasteType)
    {
        if (wasteSlots.ContainsKey(wasteType))
        {
            UpdateStockUI();
        }
    }


    // UPDATE RECIPE DISPLAY

    private void UpdateRecipeUI()
    {
        ClearWasteSlots();

        RecyclingRecipe recipe =
            shredder.GetSelectedRecyclingRecipe();

        if (recipe == null || recipe.outputMaterial == null)
        {
            recyclingRecipeName.text = "Recipe unavailable";

            recipeImage.sprite = null;
            recipeImage.enabled = false;

            UpdateStockUI();

            return;
        }

        RawMaterialData output = recipe.outputMaterial;

        recyclingRecipeName.text = output.materialName;

        recipeImage.sprite = output.materialSprite;
        recipeImage.enabled = output.materialSprite != null;

        GenerateWasteSlots();

        UpdateStockUI();
    }


    // GENERATE REQUIRED WASTE SLOTS

    private void GenerateWasteSlots()
    {
        RecyclingRecipe recipe =
            shredder.GetSelectedRecyclingRecipe();

        if (!shredder.TryGetRequiredWaste(
            recipe, out var requirements))
        {
            return;
        }

        foreach (var requirement in requirements)
        {
            WasteType wasteType = requirement.Key;

            int requiredQuantity = requirement.Value;

            int availableQuantity =
                shredder.GetAvailableWaste(wasteType);

            Sprite wasteSprite =
                GetWasteSprite(recipe, wasteType);

            RequiredWasteSlotUI newSlot = Instantiate(
                wasteSlotPrefab,
                requiredWasteContainer
            );

            newSlot.Initialize(
                wasteSprite,
                wasteType,
                availableQuantity,
                requiredQuantity
            );

            wasteSlots.Add(wasteType, newSlot);
        }
    }


    // GET SPRITE FROM RECIPE

    private Sprite GetWasteSprite(
        RecyclingRecipe recipe,
        WasteType wasteType)
    {
        foreach (var requirement in recipe.requiredWaste)
        {
            if (requirement.wasteType == wasteType)
            {
                return requirement.wasteSprite;
            }
        }

        return null;
    }


    // REMOVE PREVIOUS WASTE SLOTS

    private void ClearWasteSlots()
    {
        foreach (var entry in wasteSlots)
        {
            entry.Value.gameObject.SetActive(false);

            Destroy(entry.Value.gameObject);
        }

        wasteSlots.Clear();
    }


    // UPDATE QUANTITIES AND BUTTONS

    private void UpdateStockUI()
    {
        RecyclingRecipe recipe =
            shredder.GetSelectedRecyclingRecipe();

        int quantity = shredder.GetRecyclingQuantity();

        quantityText.text = quantity.ToString();

        bool validRecipe =
            shredder.TryGetRequiredWaste(
                recipe, out var requirements);

        decreaseBtn.interactable =
            validRecipe && quantity > 1;

        increaseBtn.interactable =
            validRecipe && quantity < 99;

        if (!validRecipe)
        {
            outputQuantityText.text = "";
            recycleButtonText.text = "Recycle";

            recycleButton.interactable = false;

            return;
        }

        foreach (var requirement in requirements)
        {
            if (wasteSlots.TryGetValue(
                requirement.Key,
                out RequiredWasteSlotUI slot))
            {
                int available =
                    shredder.GetAvailableWaste(requirement.Key);

                slot.UpdateQuantityUI(
                    available,
                    requirement.Value
                );
            }
        }

        int outputQuantity =
            shredder.GetOutputMaterialQuantity(recipe);

        outputQuantityText.text = $"x{outputQuantity}";

        if (shredder.IsRecycling())
        {
            recycleButtonText.text = "Recycling...";
        }
        else
        {
            recycleButtonText.text = $"Recycle x{outputQuantity}";
        }

        recycleButton.interactable =
            shredder.CanRecycle(recipe);
    }
}