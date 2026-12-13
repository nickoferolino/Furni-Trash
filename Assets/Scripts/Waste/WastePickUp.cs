using System.Collections;
using UnityEngine;
public class WastePickUp : MonoBehaviour, IInteractable
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float pickUpRange = 1.5f;

    [SerializeField] private bool isCarried = false;

    [Header("Ejection Settings")]
    [SerializeField] private float ejectionDuration = 0.4f;

    [SerializeField] private float bounceHeight = 0.35f;

    [SerializeField] private float ejectionRotation = 360f;

    [Header("Runtime Information")]
    [SerializeField] private bool isEjecting;

    private int originalSortingOrder;

    private GameObject player;
    private WasteData wasteData;
    private PlayerInventory playerInventory;
    private Collider2D wasteCollider;
    private Rigidbody2D rb;

    private void Start()
    {



        player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogError("Player not found! Check the Player tag.");
            return;
        }

        playerInventory = player.GetComponent<PlayerInventory>();

        if (playerInventory == null)
        {
            Debug.LogError("PlayerInventory component not found!");
        }
    }

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        rb = GetComponent<Rigidbody2D>();

        wasteCollider = GetComponent<Collider2D>();

        originalSortingOrder = spriteRenderer.sortingOrder;
    }

    public void Initialize(WasteData data)
    {
        wasteData = data;

        if (wasteData == null)
        {
            Debug.LogWarning("WasteData is not assigned!");
            return;
        }

        spriteRenderer.sprite = wasteData.wasteSprite;
    }

    public WasteType GetWasteType()
    {
        return wasteData.wasteType;
    }

    public WasteData GetWasteData()
    {
        return wasteData;
    }


    public void Interact(PlayerInventory playerInventory)
    {
        TryPickUp();
    }


    private IEnumerator EjectionRoutine(
    Vector3 startPosition,
    Vector3 landingPosition)
    {
        float elapsedTime = 0f;

        float duration = Mathf.Max(0.01f, ejectionDuration);

        Quaternion startingRotation = transform.rotation;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / duration
            );

            // Move toward the landing position.

            Vector3 currentPosition = Vector3.Lerp(
                startPosition,
                landingPosition,
                progress
            );

            // Add a curved bounce movement.

            float bounceOffset =
                Mathf.Sin(progress * Mathf.PI) *
                bounceHeight;

            currentPosition.y += bounceOffset;

            transform.position = currentPosition;


            // Rotate the waste while it is in the air.

            transform.rotation =
                startingRotation *
                Quaternion.Euler(
                    0f,
                    0f,
                    progress * ejectionRotation
                );

            yield return null;
        }


        // Ensure the waste lands at the exact position.

        transform.position = landingPosition;

        transform.rotation =
            startingRotation *
            Quaternion.Euler(
                0f,
                0f,
                ejectionRotation
            );


        // Restore the normal rendering order.

        spriteRenderer.sortingOrder =
            originalSortingOrder;


        // Restore physics and pickup interaction.

        if (rb != null)
        {
            rb.simulated = true;
        }

        if (wasteCollider != null)
        {
            wasteCollider.enabled = true;
        }

        isEjecting = false;
    }

    public void EjectWaste(
    Vector3 startPosition,
    Vector3 landingPosition)
    {
        if (!isCarried || isEjecting)
            return;

        isCarried = false;

        isEjecting = true;

        transform.SetParent(null);

        transform.position = startPosition;

        UnHighLight();

        if (wasteCollider != null)
        {
            wasteCollider.enabled = false;
        }

        if (rb != null)
        {
            rb.simulated = false;
        }

        StartCoroutine(
            EjectionRoutine(startPosition, landingPosition)
        );
    }

    public void TryPickUp()
    {
        if (wasteData == null ||
            player == null ||
            playerInventory == null ||
            isCarried ||
            isEjecting)
        {
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.transform.position
        );

        if (distance > pickUpRange)
        {
            FeedbackEvents.ShowFeedback("Too far away!");
            return;
        }

        if (playerInventory.AddToCarriedWaste(this))
        {
            isCarried = true;

            if (wasteCollider != null)
                wasteCollider.enabled = false;

            if (rb != null)
                rb.simulated = false;

            FeedbackEvents.ShowFeedback(
                $"Picked up {wasteData.wasteName}!"
            );
        }

    }

    public void HighLight()
    {
        if (wasteData == null)
            return;

        spriteRenderer.sprite = wasteData.wasteHighlight;
    }

    public void UnHighLight()
    {
        if (wasteData == null)
            return;

        spriteRenderer.sprite = wasteData.wasteSprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("MouseIndicator") &&
            !isCarried &&
            !isEjecting)
        {
            HighLight();
        }
    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("MouseIndicator") &&
            !isCarried &&
            !isEjecting)
        {
            UnHighLight();
        }
    }
}
