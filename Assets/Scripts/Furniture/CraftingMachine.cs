using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CraftingMachine : MonoBehaviour
{
    [Header("Inventory References")]
    [SerializeField] private MaterialInventory recycledMaterialsInventory;
    [SerializeField] private FurnitureInventory furnitureInventory;

    [Header("Crafting Recipes")]
    [SerializeField] private List<CraftingRecipe> craftingRecipes = new();


    [Header("UI References")]
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject machineUIPanel;
    [SerializeField] private TextMeshPro interactionText;
    [SerializeField] private float interactionRange;

    private int selectedRecipeIndex = 0;
    private int craftingQuantity = 1;

    private bool isCrafting;



    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void Update()
    {
        if (!IsCloseToShredder())
        {
            CloseMachinePanelUI();
            return;
        }



        if (Keyboard.current.eKey.isPressed)
        {
            OpenMachinePanelUI();
        }
    }

    private void OpenMachinePanelUI()
    {
        machineUIPanel.SetActive(true);
    }

    private void CloseMachinePanelUI()
    {
        machineUIPanel.SetActive(false);
    }
    private bool IsCloseToShredder()
    {
        if (Vector2.Distance(player.transform.position, transform.position) < interactionRange)
        {
            interactionText.gameObject.SetActive(true);

            return true;
        }


        interactionText.gameObject.SetActive(false);
        return false;
    }

    public CraftingRecipe GetSelectedCraftingRecipe()
    {
        if (craftingRecipes.Count == 0)
            return null;

        return craftingRecipes[selectedRecipeIndex];
    }


    public void SelectNextCraftingRecipe()
    {
        if (craftingRecipes.Count == 0)
            return;

        selectedRecipeIndex++;

        if (selectedRecipeIndex >= craftingRecipes.Count)
        {
            selectedRecipeIndex = 0;
        }

        craftingQuantity = 1;
    }


    public void SelectPreviousCraftingRecipe()
    {
        if (craftingRecipes.Count == 0)
            return;

        selectedRecipeIndex--;

        if (selectedRecipeIndex < 0)
        {
            selectedRecipeIndex = craftingRecipes.Count - 1;
        }

        craftingQuantity = 1;
    }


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

    public int GetAvailableMaterial(RawMaterialData material)
    {
        if (recycledMaterialsInventory == null)
        {
            Debug.LogWarning("Material Inventory is not assigned!");
            return 0;
        }

        if (material == null)
        {
            Debug.LogWarning("Raw Material Data is null!");
            return 0;
        }

        int quantity = recycledMaterialsInventory.GetMaterialCount(material);

        Debug.Log($"Press checking: {material.materialName}, Available: {quantity}");

        return quantity;
    }
    //public int GetAvailableMaterial(RawMaterialData material)
    //{
    //    if (recycledMaterialsInventory == null || material == null)
    //        return 0;

    //    return recycledMaterialsInventory.GetMaterialCount(material);
    //}


    public bool TryGetRequiredMaterials(
        CraftingRecipe recipe,
        out Dictionary<RawMaterialData, int> requirements)
    {
        requirements = new();

        if (recipe == null ||
            recipe.outputFurniture == null ||
            recipe.outputQuantity <= 0 ||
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


    public bool CanCraft(CraftingRecipe recipe)
    {
        if (isCrafting ||
            recycledMaterialsInventory == null ||
            furnitureInventory == null)
        {
            return false;
        }

        if (!TryGetRequiredMaterials(recipe, out var requirements))
            return false;

        foreach (var requirement in requirements)
        {
            int available = GetAvailableMaterial(requirement.Key);

            if (available < requirement.Value)
            {
                return false;
            }
        }

        return true;
    }


    public bool TryCraftSelectedRecipe()
    {
        CraftingRecipe recipe = GetSelectedCraftingRecipe();

        if (!CanCraft(recipe))
        {
            FeedbackEvents.ShowFeedback(
                "Not enough materials to craft.");

            return false;
        }

        TryGetRequiredMaterials(recipe, out var requirements);

        int batchQuantity = craftingQuantity;
        int outputQuantity = recipe.outputQuantity * batchQuantity;

        Dictionary<RawMaterialData, int> removedMaterials = new();

        isCrafting = true;

        try
        {
            foreach (var requirement in requirements)
            {
                bool removed = recycledMaterialsInventory.TryRemoveMaterial(
                    requirement.Key,
                    requirement.Value
                );

                if (!removed)
                {
                    // Return materials already consumed.
                    foreach (var entry in removedMaterials)
                    {
                        recycledMaterialsInventory.AddMaterial(
                            entry.Key,
                            entry.Value
                        );
                    }

                    FeedbackEvents.ShowFeedback("Crafting failed.");

                    return false;
                }

                removedMaterials.Add(
                    requirement.Key,
                    requirement.Value
                );
            }

            furnitureInventory.AddFurniture(
                recipe.outputFurniture,
                outputQuantity
            );

            CraftingEvents.AnnounceFurnitureCrafted(
                recipe,
                batchQuantity
            );

            FeedbackEvents.ShowFeedback(
                $"Crafted {outputQuantity}x " +
                $"{recipe.outputFurniture.furnitureName}!"
            );

            return true;
        }
        finally
        {
            isCrafting = false;
        }
    }
}