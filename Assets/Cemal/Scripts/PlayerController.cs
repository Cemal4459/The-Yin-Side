using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public enum PlayerType
    {
        White,
        Black
    }

    [Header("Player")]
    public PlayerType playerType;

    [Header("Allowed Colors")]
    public StarColor[] allowedColors;

    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 11f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Controls")]
    public bool useWASD = true;

    [Header("Interaction")]
    public float interactRange = 1f;

    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;
    private PlayerInventory inventory;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inventory = GetComponent<PlayerInventory>();
    }

    private void Update()
    {
        ReadInput();
        CheckGround();

        if (JumpPressed() && isGrounded)
        {
            Jump();
        }

        HandleInteraction();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private void ReadInput()
    {
        horizontalInput = 0f;

        if (useWASD)
        {
            if (Input.GetKey(KeyCode.A))
                horizontalInput = -1f;

            if (Input.GetKey(KeyCode.D))
                horizontalInput = 1f;
        }
        else
        {
            if (Input.GetKey(KeyCode.LeftArrow))
                horizontalInput = -1f;

            if (Input.GetKey(KeyCode.RightArrow))
                horizontalInput = 1f;
        }
    }

    private bool JumpPressed()
    {
        if (useWASD)
            return Input.GetKeyDown(KeyCode.W);

        return Input.GetKeyDown(KeyCode.UpArrow);
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void CheckGround()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    private void HandleInteraction()
    {
        KeyCode pickupKey;
        KeyCode dropKey;
        KeyCode useKey;

        if (useWASD)
        {
            pickupKey = KeyCode.E;
            dropKey = KeyCode.Q;
            useKey = KeyCode.F;
        }
        else
        {
            pickupKey = KeyCode.Keypad1;
            dropKey = KeyCode.Keypad2;
            useKey = KeyCode.Keypad3;
        }

        if (Input.GetKeyDown(pickupKey))
        {
            TryPickupStar();
        }

        if (Input.GetKeyDown(dropKey))
        {
            DropStar();
        }

        if (Input.GetKeyDown(useKey))
        {
            TryUseSocket();
        }
    }

    private void TryPickupStar()
    {
        if (inventory.HasStar())
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);

        foreach (Collider2D hit in hits)
        {
            Star star = hit.GetComponent<Star>();

            if (star != null && !star.isInsertedInDoor)
            {
                if (!CanCarryColor(star.starColor))
                {
                    Debug.Log(playerType + " cannot carry " + star.starColor);
                    return;
                }

                inventory.PickupStar(star);
                Debug.Log(gameObject.name + " picked up " + star.starColor);
                break;
            }
        }
    }

    private bool CanCarryColor(StarColor color)
    {
        foreach (StarColor allowed in allowedColors)
        {
            if (allowed == color)
                return true;
        }

        return false;
    }

    private void DropStar()
    {
        if (!inventory.HasStar())
            return;

        Vector3 dropPosition = transform.position + Vector3.right * 1f;
        inventory.DropStar(dropPosition);
    }

    private void TryUseSocket()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);

        foreach (Collider2D hit in hits)
        {
            DoorSocket socket = hit.GetComponent<DoorSocket>();

            if (socket != null)
            {
                socket.Interact(inventory);
                break;
            }
        }
    }
}