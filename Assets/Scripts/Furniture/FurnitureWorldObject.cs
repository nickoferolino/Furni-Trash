using UnityEngine;

public class FurnitureWorldObject : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Pickup Settings")]
    [SerializeField] private float pickUpRange = 1.5f;

    [Header("Rendering Settings")]
    [SerializeField] private int carriedSortingOrder = 3;


    private PlayerInventory playerInventory;
    private GameObject player;

    private Rigidbody2D rb;

    [Header("Furniture Colliders")]
    [SerializeField] private Collider2D interactionCollider;
    [SerializeField] private Collider2D physicalCollider;

    private FurnitureData furnitureData;
    private FurnitureOutput sourceOutput;

    private int defaultSortingOrder;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            defaultSortingOrder =
                spriteRenderer.sortingOrder;
        }

        player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerInventory =
                player.GetComponent<PlayerInventory>();
        }
    }


    public void Initialize(
        FurnitureData data,
        FurnitureOutput output)
    {
        if (data == null)
            return;

        furnitureData = data;
        sourceOutput = output;

        spriteRenderer.sprite = data.furnitureSprite;

        gameObject.name = data.furnitureName;

        SetCarriedState(false);
    }




    public FurnitureData GetFurnitureData()
    {
        return furnitureData;
    }

    public void Interact(PlayerInventory playerInventory)
    {
        TryPickupFurniture();
    }

    public void TryPickupFurniture()
    {
        if (furnitureData == null ||
            player == null ||
            playerInventory == null)
        {
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.transform.position
        );

        if (distance > pickUpRange)
        {
            FeedbackEvents.ShowFeedback("Too far!");
            return;
        }

        if (playerInventory.CarryFurniture(this))
        {
            NotifyCollected();
        }
    }


    public void SetCarriedState(bool isCarried)
    {
        interactionCollider.enabled = !isCarried;

        physicalCollider.enabled = !isCarried;

        if (rb != null)
        {
            rb.simulated = !isCarried;
        }

        spriteRenderer.sortingOrder =
            isCarried
                ? carriedSortingOrder
                : defaultSortingOrder;
    }


    public void NotifyCollected()
    {
        if (sourceOutput == null)
            return;

        FurnitureOutput output = sourceOutput;

        sourceOutput = null;

        output.NotifyFurnitureCollected(this);
    }

    public void SetDisplayedState()
    {
        // Display slot handles mouse interaction.
        interactionCollider.enabled = false;

        // Furniture blocks player and customer movement.
        physicalCollider.enabled = true;

        if (rb != null)
        {
            rb.simulated = true;
        }

        spriteRenderer.sortingOrder = defaultSortingOrder;
    }
}