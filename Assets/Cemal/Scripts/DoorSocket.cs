using UnityEngine;

public class DoorSocket : MonoBehaviour
{
    public StarColor requiredColor;

    [Header("Door")]
    public Collider2D doorCollider;

    [Header("Socket")]
    public Transform starPoint;

    private Star insertedStar;

    public void Interact(PlayerInventory inventory)
    {
        if (insertedStar == null)
        {
            TryInsertStar(inventory);
        }
        else
        {
            ReturnStar(inventory);
        }
    }

    private void TryInsertStar(PlayerInventory inventory)
    {
        if (!inventory.HasStar())
            return;

        if (inventory.carriedStar.starColor != requiredColor)
        {
            Debug.Log("Wrong star color!");
            return;
        }

        insertedStar = inventory.carriedStar;
        insertedStar.isInsertedInDoor = true;

        inventory.carriedStar = null;

        insertedStar.gameObject.SetActive(true);

        insertedStar.transform.position = starPoint.position;

        OpenDoor();

        Debug.Log("Door opened");
    }

    private void ReturnStar(PlayerInventory inventory)
    {
        if (inventory.HasStar())
            return;

        insertedStar.isInsertedInDoor = false;
        inventory.carriedStar = insertedStar;

        insertedStar.gameObject.SetActive(false);

        insertedStar = null;

        CloseDoor();

        Debug.Log("Door closed");
    }

    private void OpenDoor()
    {
        doorCollider.enabled = false;
    }

    private void CloseDoor()
    {
        doorCollider.enabled = true;
    }
}