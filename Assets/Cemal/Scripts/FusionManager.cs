using UnityEngine;

public class FusionManager : MonoBehaviour
{
    [Header("Referanslar")]
    public GameObject whitePlayer;
    public GameObject blackPlayer;
    public GameObject fusionBall; // Yukarıda oluşturduğumuz top objesi

    [Header("Ayarlar")]
    public float fusionDistance = 1.5f; // Birleşmek için gereken yakınlık
    public bool isFused = false;

    private void Start()
    {
        if (fusionBall != null) fusionBall.SetActive(false);
    }

   private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            // 'isOpened' kontrolünü şimdilik kaldırıyoruz çünkü bu scriptte tanımlı değil.
            // Sadece birleşmiş miyiz değil miyiz ona bakıyoruz.
            if (!isFused)
            {
                TryFusion();
            }
            else
            {
                DeFuse();
            }
        }
    }

    void TryFusion()
    {
        // İki karakter arası mesafeyi ölç
        float dist = Vector2.Distance(whitePlayer.transform.position, blackPlayer.transform.position);

        if (dist <= fusionDistance)
        {
            isFused = true;
            
            // Karakterlerin tam ortasını bul
            Vector3 centerPos = (whitePlayer.transform.position + blackPlayer.transform.position) / 2;
            
            // Karakterleri kapat
            whitePlayer.SetActive(false);
            blackPlayer.SetActive(false);

            // Topu aç ve ortaya ışınla
            fusionBall.SetActive(true);
            fusionBall.transform.position = centerPos;

            Debug.Log("FÜZYON BAŞARILI! Karakterler birleşti.");
        }
        else
        {
            Debug.Log("Karakterler birleşmek için çok uzak!");
        }
    }
    private void OnDrawGizmosSelected()
{
    if (fusionBall != null)
    {
        Gizmos.color = Color.red;
        Vector3 checkPos = fusionBall.transform.position + new Vector3(0, 0.2f, 0);
        Gizmos.DrawWireCube(checkPos, new Vector3(0.4f, 0.8f, 0));
    }
}

    void DeFuse()
{
    // AYARLAR (Buradaki değerleri değiştirerek hassasiyeti ayarlayabilirsin)
    // Karakterlerin sığması için gereken genişlik ve yükseklik
    Vector2 characterSize = new Vector2(0.4f, 0.8f); // Bunları küçültürsen daha dar yerlerde ayrılabilirler
    
    // Kontrolün yapılacağı merkez nokta (Topun biraz yukarısına bakması için)
    Vector2 checkPos = (Vector2)fusionBall.transform.position + new Vector2(0, 0.2f);

    // Görsel hata kontrolü: Unity Editor'da bu kutuyu görmek için (İsteğe bağlı)
    // Debug.DrawLine gibi komutlarla sahne ekranında kutuyu görebilirsin.

    // TAVAN KONTROLÜ: Belirlediğimiz kutu içinde "Ground" layer'ına çarpan bir şey var mı?
    bool isBlocked = Physics2D.OverlapBox(checkPos, characterSize, 0, LayerMask.GetMask("Ground"));

    if (!isBlocked)
    {
        isFused = false;
        
        // Karakterleri aç ve konumlandır
        whitePlayer.transform.position = fusionBall.transform.position;
        blackPlayer.transform.position = fusionBall.transform.position;
        
        whitePlayer.SetActive(true);
        blackPlayer.SetActive(true);
        fusionBall.SetActive(false);
        
        Debug.Log("Ayrılma Güvenli: Karakterler serbest.");
    }
    else
    {
        // Karakter titremesi veya ses efekti buraya gelebilir
        Debug.LogWarning("DİKKAT: Tavan çok alçak, burada ayrılamazsın!");
    }
}
}