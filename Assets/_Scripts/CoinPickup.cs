using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [Header("Görsel ve Ses Ayarları")]
    public GameObject explosionVFX; // Oluşturduğun Prefab'ı buraya atacağız
    public AudioClip collectSound;  // Para sesini buraya atacağız
    [Range(0, 1)] public float sesSiddeti = 0.5f; // Sesi kısmak istersen diye

    // Kilit değişkeni - başlangıçta toplanmadı (false)
    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Çarpan şeyin Oyuncu (Player) olup olmadığını kontrol et
        // Not: Player objenin Tag'ini "Player" yapmayı unutma!
        if (other.CompareTag("Player"))
        {
            // KRİTİK: Eğer daha önce toplandıysa, geri dön ve hiçbir şey yapma
            if (isCollected) return;

            // İlk defa toplanıyor - kilidi kapat
            isCollected = true;
            
            // Collider'ı hemen devre dışı bırak - başka trigger olmasın
            GetComponent<Collider2D>().enabled = false;

            Topla();
        }
    }

    void Topla()
    {
        // 1. SESİ ÇAL (Özel Yöntem)
        // Normal AudioSource kullanırsak, obje yok olunca ses de kesilir.
        // PlayClipAtPoint, ses için geçici bir hoparlör yaratır ve işi bitince yok eder.
        float sesSüresi = 2.0f; // Varsayılan süre
        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position, sesSiddeti);
            sesSüresi = collectSound.length; // Ses efektinin gerçek süresini al
        }

        // 2. EFEKTİ YARAT
        if (explosionVFX != null)
        {
            // Efekti paranın olduğu pozisyonda oluştur
            GameObject vfx = Instantiate(explosionVFX, transform.position, Quaternion.identity);
            
            
            // Efekt ses bitene kadar oynatılsın - VFX'i ses süresi kadar sonra sil
            Destroy(vfx, sesSüresi);
        }

        // 3. PARAYI YOK ET
        Destroy(gameObject);
    }
}