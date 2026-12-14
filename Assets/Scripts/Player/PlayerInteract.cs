using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private GameObject mouseIndicator;

    [SerializeField] private LayerMask interactableLayer;

    [SerializeField]
    private DayTimeManager dayTimeManager;

    private PlayerMovement playerMovement;
    private PlayerInventory playerInventory;

    private Vector2 mousePos;


    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();

        playerInventory = GetComponent<PlayerInventory>();
    }


    private void Update()
    {
        if (dayTimeManager != null &&
    dayTimeManager.IsDayCompleted())
        {
            return;
        }

        MoveMouseIndicatorToMousePos();

        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Prevent interaction through UI panels.
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            TryInteract();
        }
    }


    private void MoveMouseIndicatorToMousePos()
    {
        mousePos = playerMovement.GetMousePosition();

        if (mouseIndicator != null)
        {
            mouseIndicator.transform.position =
                new Vector3(mousePos.x, mousePos.y, 0f);
        }
    }


    private void TryInteract()
    {
        Collider2D hit = Physics2D.OverlapPoint(
            mousePos,
            interactableLayer
        );

        if (hit == null)
            return;


        IInteractable interactable =
            hit.GetComponentInParent<IInteractable>();

        if (interactable != null)
        {
            interactable.Interact(playerInventory);
        }
    }
}