using UnityEngine;

public class SpearController : MonoBehaviour
{
    [Header("Mızrak Ayarları")]
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float throwForce = 20f;
    [SerializeField] private float autoPickUpTime = 5f; // 5 saniye sonra otomatik al
    [SerializeField] private float ignorePlayerTime = 0.5f; // Atıldıktan sonra 0.5 saniye Player'ı ignore et
    
    private Camera mainCamera;
    private Transform playerTransform;
    private bool isInHand = true;
    private Rigidbody2D rb;
    private bool canPickUp = false;
    private float pickUpTimer = 0f;
    private float ignorePlayerTimer = 0f; // Player'ı ignore etme timer'ı
    private Vector3 initialLocalPosition; // Başlangıç pozisyonunu kaydet

    private void Start()
    {
        mainCamera = Camera.main;
        playerTransform = transform.parent;
        rb = GetComponent<Rigidbody2D>();
        
        // Başlangıç pozisyonunu kaydet
        initialLocalPosition = transform.localPosition;
        
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        
        // Başlangıçta elde, kinematic mode
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        
        // Order in Layer'ı 1 yap
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingOrder = 1;
        }
        
        if (playerTransform == null)
        {
            Debug.LogError("Mızrak Player'ın child'ı olmalı!");
        }

        // Elde iken collider'ları kapat (elde çarpışmaya gerek yok)
        SetCollidersEnabled(false);
    }

    private void Update()
    {
        // Elde ise mouse'a doğru dönsün
        if (isInHand)
        {
            RotateTowardsMouse();
            
            // Sol click - mızrakı fırla
            if (Input.GetMouseButtonDown(0))
            {
                ThrowSpear();
            }
        }
        
        // Yerde ise timer kontrol et
        if (!isInHand)
        {
            // Ignore timer'ı çalıştır
            if (ignorePlayerTimer > 0)
            {
                ignorePlayerTimer -= Time.deltaTime;
                Debug.Log($"Player ignore timer: {ignorePlayerTimer:F2}s");
            }
            
            if (canPickUp)
            {
                pickUpTimer += Time.deltaTime;
                
                Debug.Log($"Mızrak yerde bekliyor... Timer: {pickUpTimer:F2}/{autoPickUpTime}");
                
                // 5 saniye sonra otomatik al
                if (pickUpTimer >= autoPickUpTime)
                {
                    Debug.Log("5 saniye doldu, mızrak otomatik alınıyor!");
                    PickUp();
                }
            }
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Yerde olan mızrak, oyuncu değtiyse al (ANCAK ignore timer dolmuşsa)
        if (!isInHand && canPickUp && collision.CompareTag("Player") && ignorePlayerTimer <= 0)
        {
            Debug.Log("Player mızrağa değdi, alınıyor!");
            PickUp();
        }
        else if (!isInHand && collision.CompareTag("Player") && ignorePlayerTimer > 0)
        {
            Debug.Log($"Player ignore ediliyor, kalan süre: {ignorePlayerTimer:F2}s");
        }
    }

    private void RotateTowardsMouse()
    {
        if (mainCamera == null)
            return;

        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector3 spearPos = transform.position;
        Vector3 direction = (mousePos - spearPos).normalized;
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    private void ThrowSpear()
    {
        isInHand = false;
        ignorePlayerTimer = ignorePlayerTime; // Player'ı ignore timer'ını başlat
        Debug.Log($"Mızrak fırlatıldı! Player {ignorePlayerTime}s boyunca ignore edilecek");
        
        // Fizik aktif et
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        
        // Mızrağı parent'tan çıkar
        transform.parent = null;
        
        // Mouse yönüne doğru fırla
        Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector3 direction = (mousePos - transform.position).normalized;
        
        rb.linearVelocity = direction * throwForce;
        
        // Tüm collider'ları aç (child'lar dahil)
        SetCollidersEnabled(true);
    }

    public void OnThrownSpearHit()
    {
        Debug.Log("OnThrownSpearHit çağrıldı!");
        // Mızrak çarptı, durulsun ve yerde kalacak
        rb.linearVelocity = Vector3.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        canPickUp = true;
        pickUpTimer = 0f; // Timer sıfırla
        Debug.Log($"canPickUp = {canPickUp}, pickUpTimer sıfırlandı");
    }

    private void PickUp()
    {
        Debug.Log("PickUp çağrıldı!");
        isInHand = true;
        canPickUp = false;
        pickUpTimer = 0f;
        
        // hasHit'i sıfırla (bir sonraki atışta tekrar çarpışabilmesi için)
        var thrownSpearCollision = GetComponent<ThrownSpearCollision>();
        if (thrownSpearCollision != null)
        {
            thrownSpearCollision.ResetHit();
        }
        
        // Physicsı kapat
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector3.zero;
        rb.gravityScale = 0f;
        
        // Yeniden player'ın child'ı yap
        transform.parent = playerTransform;
        transform.localPosition = initialLocalPosition; // Elde belirlediğin pozisyona geri koy
        transform.localRotation = Quaternion.identity; // Rotasyonu sıfırla

        // Elde iken collider'ları kapat
        SetCollidersEnabled(false);
    }

    private void SetCollidersEnabled(bool enabled)
    {
        var colliders = GetComponentsInChildren<Collider2D>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = enabled;
        }
    }
}
