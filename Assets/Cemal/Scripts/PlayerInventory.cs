using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public Star carriedStar;

    public bool HasStar()
    {
        return carriedStar != null;
    }

    public void PickupStar(Star star)
    {
        carriedStar = star;
        star.gameObject.SetActive(false);
    }

    public Star DropStar(Vector3 dropPosition)
    {
        Star temp = carriedStar;

        carriedStar = null;

        temp.transform.position = dropPosition;
        temp.gameObject.SetActive(true);

        return temp;
    }
}