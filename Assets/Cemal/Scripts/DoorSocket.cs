using UnityEngine;

public class DoorSocket : MonoBehaviour
{
    [Header("Ayarlar")]
    public StarColor requiredColor; 
    public SpriteRenderer doorRenderer; 
    public Sprite openDoorSprite; 
    public Sprite closedDoorSprite; 
    public GameObject starOnDoor; // Kapı üzerindeki o siyah/renkli yıldız görseli

    [Header("Durum")]
    public Star insertedStar; // Kapıya takılı olan asıl yıldız verisi
    public bool isOpened => insertedStar != null;
    private Collider2D doorCollider;

    private void Awake()
    {
        doorCollider = GetComponent<Collider2D>();
        if(starOnDoor != null) starOnDoor.SetActive(false);
        if(doorRenderer != null) doorRenderer.sprite = closedDoorSprite;
    }

    public void Interact(PlayerInventory playerInv)
    {
        if (!isOpened)
        {
            // KAPI KAPALIYSA: Yıldız takma kontrolü
            if (playerInv.HasStar() && playerInv.carriedStar.starColor == requiredColor)
            {
                PlaceStar(playerInv);
            }
        }
        else
        {
            // KAPI AÇIKSA: Geri alma kontrolü
            // GDD KURALI: Sadece doğru karakter kendi yıldızını geri alabilir!
            if (!playerInv.HasStar() && insertedStar.isDarkColor == playerInv.isBlackPlayer)
            {
                RemoveStar(playerInv);
            }
            else if (insertedStar.isDarkColor != playerInv.isBlackPlayer)
            {
                Debug.Log("Bu yıldız senin karakterine ait değil, geri alamazsın!");
            }
        }
    }

    private void PlaceStar(PlayerInventory playerInv)
    {
        insertedStar = playerInv.carriedStar; // Yıldız referansını sakla
        playerInv.carriedStar = null; // Envanterden çıkar
        
        starOnDoor.SetActive(true); // Kapıdaki görseli aç
        doorRenderer.sprite = openDoorSprite; // Kapıyı aç
        
        // HATA BURADAYDI: isOpened = true; satırını sildik çünkü otomatik hesaplanıyor.

        if(doorCollider != null) doorCollider.isTrigger = true; 
        
        playerInv.UpdateUI(); 
    }

    private void RemoveStar(PlayerInventory playerInv)
    {
        // Yıldızı tekrar envantere ver
        playerInv.carriedStar = insertedStar;
        
        // Kapıdaki görseli sıfırla
        starOnDoor.SetActive(false);
        doorRenderer.sprite = closedDoorSprite;
        
        if(doorCollider != null) doorCollider.isTrigger = false;
        
        // HATA BURADAYDI: isOpened = false; satırını sildik.
        
        insertedStar = null; // Bu satır çalıştığında isOpened zaten kendiliğinden false olur.
        playerInv.UpdateUI(); 
    }
}