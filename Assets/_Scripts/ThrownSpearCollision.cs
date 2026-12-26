using UnityEngine;

public class ThrownSpearCollision : MonoBehaviour
{
    [Header("Çarpışma Ayarları")]
    [SerializeField] private string enemyTag = "Enemy";
    [SerializeField] private string groundTag = "Zemin";
    
    [Header("Görsel Efektler")]
    [SerializeField] private GameObject hitVFX; // Enemy'ye çarpınca çıkacak efekt
    [SerializeField] private float vfxDestroyTime = 1f; // VFX kaç saniye sonra yok olsun

    [Header("Ses Efektleri")]
    [SerializeField] private AudioClip hitSFX; // Enemy'ye çarpınca çalınacak ses
    [Range(0f, 1f)] [SerializeField] private float hitSFXVolume = 0.8f; // Ses şiddeti
    
    private SpearController spearController;
    private bool hasHit = false;

    private void Start()
    {
        spearController = GetComponent<SpearController>();
    }

    // Mızrak geri alındığında hasHit'i sıfırla
    public void ResetHit()
    {
        Debug.Log("ThrownSpearCollision: hasHit sıfırlandı");
        hasHit = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"Mızrak çarpıştı: {collision.name} (Tag: {collision.tag})");
        if (hasHit)
        {
            Debug.Log("hasHit zaten true, bu çarpışma göz ardı edildi");
            return;
        }
        
        // Enemy'ye çarptı (trigger üzerinden)
        var enemyHealth = collision.GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null || IsEnemyTransform(collision.transform) || (collision.transform.parent != null && IsEnemyTransform(collision.transform.parent)) || IsEnemyTransform(collision.transform.root))
        {
            Debug.Log("Enemy'ye çarpıldı!");
            hasHit = true;
            
            // VFX'i çarpışma noktasında oluştur - Enemy'nin pozisyonunu kullan
            Vector3 hitPosition = collision.transform.position;
            Debug.Log($"Enemy pozisyonu: {hitPosition}");
            // VFX'i enemy'nin child'ı olarak ekle ki sorting/layer uygun olsun
            SpawnHitVFX(hitPosition, collision.transform);
            
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(1);
            }
            else
            {
                // EnemyHealth yoksa düşman objesini yok et (parent/root güvenliği)
                var enemyGo = collision.transform.root.gameObject;
                Destroy(enemyGo);
            }
            spearController.OnThrownSpearHit();
            return;
        }
        // Zemine çarptı (trigger üzerinden)
        else if (IsGroundTransform(collision.transform)
                 || (collision.transform.parent != null && IsGroundTransform(collision.transform.parent))
                 || IsGroundTransform(collision.transform.root))
        {
            Debug.Log("Zemin'e çarpıldı!");
            hasHit = true;
            spearController.OnThrownSpearHit();
        }
        else
        {
            Debug.Log("Bu objeye çarpmayı göz ardı ediyoruz (Player, Coin, vb.)");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"Mızrak (Collision) çarpıştı: {collision.gameObject.name} (Tag: {collision.gameObject.tag})");
        if (hasHit) return;

        // Enemy'ye çarptı (non-trigger collider)
        var enemyHealth = collision.transform.GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null || IsEnemyTransform(collision.transform) || (collision.transform.parent != null && IsEnemyTransform(collision.transform.parent)) || IsEnemyTransform(collision.transform.root))
        {
            hasHit = true;
            
            // VFX'i çarpışma noktasında oluştur ve enemy'e bağla
            SpawnHitVFX(collision.transform.position, collision.transform);
            
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(1);
            }
            else
            {
                Destroy(collision.transform.root.gameObject);
            }
            spearController.OnThrownSpearHit();
            return;
        }

        // Zemine çarptı (non-trigger collider)
        if (IsGroundTransform(collision.transform)
            || (collision.transform.parent != null && IsGroundTransform(collision.transform.parent))
            || IsGroundTransform(collision.transform.root))
        {
            hasHit = true;
            spearController.OnThrownSpearHit();
            return;
        }
    }

    // CompareTag yerine string karşılaştırma kullanarak tanımlı olmayan tag hatasını önler
    private bool IsGroundTransform(Transform t)
    {
        if (t == null) return false;
        var tagName = t.gameObject.tag;
        bool isGround = tagName == groundTag || tagName == "Zemin" || tagName == "Ground";
        Debug.Log($"IsGroundTransform kontrol: {t.name} -> tag={tagName}, sonuç={isGround}");
        // groundTag (varsayılan: "Zemin") + olası alternatif: "Ground"
        return isGround;
    }

    private bool IsEnemyTransform(Transform t)
    {
        if (t == null) return false;
        // EnemyHealth bileşeni varsa kesin düşmandır
        if (t.GetComponent<EnemyHealth>() != null) return true;
        var tagName = t.gameObject.tag;
        // Tag bazlı kontrol (hem serialized enemyTag hem sabit "Enemy")
        return tagName == enemyTag || tagName == "Enemy";
    }

    private void SpawnHitVFX(Vector3 position, Transform attachTo)
    {
        if (hitVFX != null)
        {
            // VFX'i çarpışma noktasında oluştur - Z pozisyonunu 0 yap
            Vector3 vfxPosition = new Vector3(position.x, position.y, 0);
            GameObject vfx = Instantiate(hitVFX, vfxPosition, Quaternion.identity);
            
            // VFX'i aktif et
            vfx.SetActive(true);

            // SFX: Enemy'e çarpınca ses çal (VFX'e bağlı oynat ki VFX bitince dursun)
            if (hitSFX != null)
            {
                var audioSrc = vfx.GetComponent<AudioSource>();
                if (audioSrc == null)
                {
                    audioSrc = vfx.AddComponent<AudioSource>();
                }
                audioSrc.clip = hitSFX;
                audioSrc.volume = hitSFXVolume;
                audioSrc.loop = false;
                audioSrc.playOnAwake = false;
                // 2D çal (mesafeden etkilenmesin). İstersen 3D için 1f yapabilirsin.
                audioSrc.spatialBlend = 0f;
                audioSrc.Play();
                Debug.Log($"✓ Hit SFX (attached) çalındı: {hitSFX.name} vol={hitSFXVolume}");
            }

            // Enemy'e parent et (attachTo verilmişse)
            if (attachTo != null)
            {
                vfx.transform.SetParent(attachTo, true);
                Debug.Log($"VFX parent: {attachTo.name}");
            }
            
            // Scale'i kontrol et - çok küçükse büyüt
            if (vfx.transform.localScale.magnitude < 0.1f)
            {
                vfx.transform.localScale = Vector3.one;
                Debug.Log("VFX scale çok küçüktü, Vector3.one yapıldı");
            }
            
            Debug.Log($"=== VFX SPAWN EDİLDİ ===");
            Debug.Log($"VFX İsim: {vfx.name}");
            Debug.Log($"VFX Pozisyon: {vfx.transform.position}");
            Debug.Log($"VFX Scale: {vfx.transform.localScale}");
            Debug.Log($"VFX Rotation: {vfx.transform.rotation.eulerAngles}");
            Debug.Log($"VFX Aktif mi: {vfx.activeSelf}");
            Debug.Log($"VFX Layer: {LayerMask.LayerToName(vfx.layer)}");
            
            // Kamera pozisyonunu da kontrol et
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                Debug.Log($"Kamera Pozisyon: {mainCam.transform.position}");
                Debug.Log($"Kamera ile VFX arası mesafe: {Vector3.Distance(mainCam.transform.position, vfx.transform.position)}");
            }
            
            // Tüm component'leri listele
            Component[] components = vfx.GetComponents<Component>();
            Debug.Log($"VFX'deki component sayısı: {components.Length}");
            foreach (var comp in components)
            {
                Debug.Log($"  - {comp.GetType().Name}");
            }
            
            // Particle System var mı kontrol et
            ParticleSystem particleSystem = vfx.GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                particleSystem.Play();
                Debug.Log("✓ Particle System BULUNDU ve OYNATILDI!");
                Debug.Log($"Particle isPlaying: {particleSystem.isPlaying}, particleCount: {particleSystem.particleCount}");
                
                // Renderer ayarlarını kontrol et
                var psRenderer = particleSystem.GetComponent<ParticleSystemRenderer>();
                if (psRenderer != null)
                {
                    psRenderer.sortingOrder = 100;
                    // Eğer parent'ın SpriteRenderer'ı varsa aynı sorting layer'ı kullan
                    var parentSr = attachTo != null ? attachTo.GetComponentInParent<SpriteRenderer>() : null;
                    if (parentSr != null)
                    {
                        psRenderer.sortingLayerName = parentSr.sortingLayerName;
                        psRenderer.sortingOrder = Mathf.Max(parentSr.sortingOrder + 1, psRenderer.sortingOrder);
                    }
                    else
                    {
                        psRenderer.sortingLayerName = "Default";
                    }
                    Debug.Log($"Particle Renderer SortingOrder: {psRenderer.sortingOrder}, Layer: {psRenderer.sortingLayerName}");
                    Debug.Log($"Particle Renderer enabled: {psRenderer.enabled}, renderMode: {psRenderer.renderMode}");
                }
                
                float destroyTime = particleSystem.main.duration + particleSystem.main.startLifetime.constantMax + 0.5f;
                Destroy(vfx, destroyTime);
                Debug.Log($"Particle System {destroyTime} saniye sonra yok edilecek");
                return;
            }
            
            // SpriteRenderer var mı kontrol et
            SpriteRenderer vfxRenderer = vfx.GetComponent<SpriteRenderer>();
            if (vfxRenderer != null)
            {
                vfxRenderer.sortingOrder = 100;
                // Parent'ın SpriteRenderer sorting layer'ını miras al
                var parentSr = attachTo != null ? attachTo.GetComponentInParent<SpriteRenderer>() : null;
                if (parentSr != null)
                {
                    vfxRenderer.sortingLayerName = parentSr.sortingLayerName;
                    vfxRenderer.sortingOrder = Mathf.Max(parentSr.sortingOrder + 1, vfxRenderer.sortingOrder);
                }
                else
                {
                    vfxRenderer.sortingLayerName = "Default";
                }
                Debug.Log($"✓ SpriteRenderer BULUNDU");
                Debug.Log($"  SortingLayer: {vfxRenderer.sortingLayerName}, Order: {vfxRenderer.sortingOrder}");
                Debug.Log($"  Sprite: {vfxRenderer.sprite?.name}, Color: {vfxRenderer.color}, Enabled: {vfxRenderer.enabled}");
                Debug.Log($"  Material: {vfxRenderer.material?.name}");
            }
            
            // Animator var mı kontrol et
            Animator vfxAnimator = vfx.GetComponent<Animator>();
            if (vfxAnimator != null)
            {
                vfxAnimator.enabled = true;
                Debug.Log($"✓ Animator BULUNDU ve AKTİF EDİLDİ!");
                Debug.Log($"  Controller: {vfxAnimator.runtimeAnimatorController?.name}");
                
                if (vfxAnimator.runtimeAnimatorController != null)
                {
                    AnimationClip[] clips = vfxAnimator.runtimeAnimatorController.animationClips;
                    Debug.Log($"  Animasyon clip sayısı: {clips.Length}");
                    if (clips.Length > 0)
                    {
                        Debug.Log($"  İlk clip: {clips[0].name}, length: {clips[0].length}");
                        float destroyTime = clips[0].length + 0.5f;
                        Destroy(vfx, destroyTime);
                        Debug.Log($"Animasyon {destroyTime} saniye sonra yok edilecek");
                        return;
                    }
                }
            }
            
            // Varsayılan süreyle yok et
            Destroy(vfx, vfxDestroyTime);
            Debug.Log($"⚠ VFX varsayılan süre ({vfxDestroyTime}s) ile yok edilecek");
        }
        else
        {
            Debug.LogError("❌ Hit VFX prefab ATANMAMIŞ!");
        }
    }
}
