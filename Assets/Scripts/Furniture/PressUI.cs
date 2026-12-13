
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PressUI : MonoBehaviour
{
    [Header("Machine Reference")]
    [SerializeField] private CraftingMachine craftingMachine;

    [Header("Recipe Selection")]
    [SerializeField] private Image craftingImage;
    [SerializeField] private TextMeshProUGUI craftingNameText;
    [SerializeField] private Button backBtn;
    [SerializeField] private Button nextBtn;

    [Header("Required Materials")]
    [SerializeField] private RequiredMaterialSlotUI materialSlotPrefab;
    [SerializeField] private Transform requiredMaterialsContainer;

    [Header("Quantity Selector")]
    [SerializeField] private Button decreaseBtn;
    [SerializeField] private Button increaseBtn;
    [SerializeField] private TextMeshProUGUI quantityText;

    [Header("Crafting Button")]
    [SerializeField] private Button craftBtn;
    [SerializeField] private TextMeshProUGUI craftButtonText;

    [Header("Close Button")]
    [SerializeField] private Button closeBtn;


    private Dictionary<RawMaterialData, RequiredMaterialSlotUI>
        materialSlots = new();


    private void OnEnable()
    {
        backBtn.onClick.AddListener(OnPreviousRecipeClicked);
        nextBtn.onClick.AddListener(OnNextRecipeClicked);

        decreaseBtn.onClick.AddListener(OnDecreaseClicked);
        increaseBtn.onClick.AddListener(OnIncreaseClicked);

        craftBtn.onClick.AddListener(OnCraftClicked);
        closeBtn.onClick.AddListener(ClosePress);

        RecycleEvents.OnWasteRecycledStockChanged +=
            HandleMaterialStockChanged;

        craftingMachine.OnCraftingStateChanged += UpdateStockUI;

        UpdateRecipeUI();
    }


    private void OnDisable()
    {
        backBtn.onClick.RemoveListener(OnPreviousRecipeClicked);
        nextBtn.onClick.RemoveListener(OnNextRecipeClicked);

        decreaseBtn.onClick.RemoveListener(OnDecreaseClicked);
        increaseBtn.onClick.RemoveListener(OnIncreaseClicked);

        craftBtn.onClick.RemoveListener(OnCraftClicked);
        closeBtn.onClick.RemoveListener(ClosePress);

        RecycleEvents.OnWasteRecycledStockChanged -=
            HandleMaterialStockChanged;

        craftingMachine.OnCraftingStateChanged -= UpdateStockUI;
    }


    private void OnPreviousRecipeClicked()
    {
        craftingMachine.SelectPreviousCraftingRecipe();

        UpdateRecipeUI();
    }


    private void OnNextRecipeClicked()
    {
        craftingMachine.SelectNextCraftingRecipe();

        UpdateRecipeUI();
    }


    private void OnDecreaseClicked()
    {
        craftingMachine.DecreaseCraftingQuantity();

        UpdateStockUI();
    }


    private void OnIncreaseClicked()
    {
        craftingMachine.IncreaseCraftingQuantity();

        UpdateStockUI();
    }


    private void OnCraftClicked()
    {
        craftingMachine.TryCraftSelectedRecipe();

        UpdateStockUI();
    }


    private void HandleMaterialStockChanged(RawMaterialData material)
    {
        if (materialSlots.ContainsKey(material))
        {
            UpdateStockUI();
        }
    }


    private void ClosePress()
    {
        craftingMachine.CloseMachineUI();
    }


    private void UpdateRecipeUI()
    {
        ClearMaterialSlots();

        CraftingRecipe recipe =
            craftingMachine.GetSelectedCraftingRecipe();

        if (recipe == null || recipe.outputFurniture == null)
        {
            craftingNameText.text = "Recipe unavailable";

            craftingImage.sprite = null;
            craftingImage.enabled = false;

            UpdateStockUI();

            return;
        }

        FurnitureData furniture = recipe.outputFurniture;

        craftingNameText.text = furniture.furnitureName;

        craftingImage.sprite = furniture.furnitureSprite;

        craftingImage.enabled = furniture.furnitureSprite != null;

        GenerateMaterialSlots();

        UpdateStockUI();
    }


    private void GenerateMaterialSlots()
    {
        CraftingRecipe recipe =
            craftingMachine.GetSelectedCraftingRecipe();

        if (!craftingMachine.TryGetRequiredMaterials(
            recipe, out var requirements))
        {
            return;
        }

        foreach (var requirement in requirements)
        {
            RawMaterialData material = requirement.Key;

            int requiredQuantity = requirement.Value;

            int availableQuantity =
                craftingMachine.GetAvailableMaterial(material);

            RequiredMaterialSlotUI newSlot = Instantiate(
                materialSlotPrefab,
                requiredMaterialsContainer
            );

            newSlot.Initialize(
                material,
                availableQuantity,
                requiredQuantity
            );

            materialSlots.Add(material, newSlot);
        }
    }


    private void ClearMaterialSlots()
    {
        foreach (var entry in materialSlots)
        {
            entry.Value.gameObject.SetActive(false);

            Destroy(entry.Value.gameObject);
        }

        materialSlots.Clear();
    }


    private void UpdateStockUI()
    {
        CraftingRecipe recipe =
            craftingMachine.GetSelectedCraftingRecipe();

        int quantity = craftingMachine.GetCraftingQuantity();

        quantityText.text = quantity.ToString();

        bool validRecipe =
            craftingMachine.TryGetRequiredMaterials(
                recipe, out var requirements);

        decreaseBtn.interactable =
            validRecipe && quantity > 1;

        increaseBtn.interactable =
            validRecipe && quantity < 99;

        if (!validRecipe)
        {
            craftBtn.interactable = false;

            craftButtonText.text = "Craft";

            return;
        }


        foreach (var requirement in requirements)
        {
            if (materialSlots.TryGetValue(
                requirement.Key,
                out RequiredMaterialSlotUI slot))
            {
                int available =
                    craftingMachine.GetAvailableMaterial(
                        requirement.Key
                    );

                slot.UpdateQuantity(
                    available,
                    requirement.Value
                );
            }
        }


        switch (craftingMachine.GetMachineState())
        {
            case MachineState.Idle:

                if (craftingMachine.IsOutputOccupied())
                {
                    craftButtonText.text = "Collect Output";
                }
                else
                {
                    craftButtonText.text = $"Craft x{quantity}";
                }

                break;


            case MachineState.Crafting:

                craftButtonText.text = "Crafting...";

                break;


            case MachineState.WaitingForOutput:

                craftButtonText.text = "Collect Output";

                break;
        }


        craftBtn.interactable =
            craftingMachine.CanCraft(recipe);
    }
}
