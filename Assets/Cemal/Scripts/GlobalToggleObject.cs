using UnityEngine;

public class GlobalToggleObject : MonoBehaviour
{
    [Header("Positions")]
    public Vector3 activePosition;
    public Vector3 inactivePosition;

    [Header("State")]
    public bool isActive = true;

    [Header("Move Speed")]
    public float moveSpeed = 5f;

    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();

        if (isActive)
        {
            transform.localPosition = activePosition;
        }
        else
        {
            transform.localPosition = inactivePosition;
        }

        UpdateCollider();
    }

    private void Update()
    {
        Vector3 targetPos = isActive ? activePosition : inactivePosition;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPos,
            moveSpeed * Time.deltaTime
        );
    }

    public void Toggle()
    {
        isActive = !isActive;

        UpdateCollider();
    }

    private void UpdateCollider()
    {
        if (col != null)
        {
            col.enabled = isActive;
        }
    }
}