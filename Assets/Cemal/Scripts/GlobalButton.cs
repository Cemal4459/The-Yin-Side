using UnityEngine;

public class GlobalButton : MonoBehaviour
{
    [Header("Target")]
    public GlobalToggleObject targetObject;

    [Header("Sprites")]
    public Sprite idleSprite;
    public Sprite pressedSprite;

    private bool playerInside = false;
    private bool isPressed = false;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        UpdateVisual();
    }

    private void Update()
    {
        if (!playerInside)
            return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleButton();
        }
    }

    private void ToggleButton()
    {
        isPressed = !isPressed;

        if (targetObject != null)
        {
            targetObject.Toggle();
        }

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (sr == null)
            return;

        sr.sprite = isPressed ? pressedSprite : idleSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}