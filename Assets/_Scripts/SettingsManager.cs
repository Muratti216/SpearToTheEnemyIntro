using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class SettingsManager : MonoBehaviour
{
    [Header("UI Referansları")]
    public TMP_Dropdown cozunurlukDropdown;
    public GameObject ayarlarPanel;

    private Resolution[] cozunurlukler;
    private List<Resolution> filtrelenmisListe = new List<Resolution>();

    void Start()
    {
        // Ayarlar panelini başlangıçta kapat
        if (ayarlarPanel != null)
            ayarlarPanel.SetActive(false);

        CozunurlukleriAyarla();
    }

    void CozunurlukleriAyarla()
    {
        // Sistemdeki tüm çözünürlükleri al
        cozunurlukler = Screen.resolutions;
        
        // Dropdown'u temizle
        if (cozunurlukDropdown != null)
            cozunurlukDropdown.ClearOptions();

        List<string> secenekler = new List<string>();
        filtrelenmisListe.Clear();

        // Her çözünürlüğü listele (60Hz refresh rate ile)
        HashSet<string> eklenenCozunurlukler = new HashSet<string>();
        
        for (int i = 0; i < cozunurlukler.Length; i++)
        {
            string secenek = cozunurlukler[i].width + " x " + cozunurlukler[i].height;
            
            // Aynı çözünürlüğü birden fazla kez eklememek için kontrol et
            if (!eklenenCozunurlukler.Contains(secenek))
            {
                secenekler.Add(secenek);
                filtrelenmisListe.Add(cozunurlukler[i]);
                eklenenCozunurlukler.Add(secenek);
            }
        }

        // İstediğiniz özel çözünürlükleri ekleyin (eğer listede yoksa)
        EkstraOzelCozunurlukEkle("1920 x 1080", 1920, 1080, ref secenekler, ref eklenenCozunurlukler);
        EkstraOzelCozunurlukEkle("2560 x 1600", 2560, 1600, ref secenekler, ref eklenenCozunurlukler);

        if (cozunurlukDropdown != null)
        {
            cozunurlukDropdown.AddOptions(secenekler);

            // Mevcut çözünürlüğü bul ve seç
            int mevcutCozunurlukIndex = 0;
            for (int i = 0; i < filtrelenmisListe.Count; i++)
            {
                if (filtrelenmisListe[i].width == Screen.currentResolution.width &&
                    filtrelenmisListe[i].height == Screen.currentResolution.height)
                {
                    mevcutCozunurlukIndex = i;
                    break;
                }
            }

            cozunurlukDropdown.value = mevcutCozunurlukIndex;
            cozunurlukDropdown.RefreshShownValue();
        }
    }

    // Özel çözünürlük eklemek için yardımcı fonksiyon
    void EkstraOzelCozunurlukEkle(string secenek, int width, int height, ref List<string> secenekler, ref HashSet<string> eklenenCozunurlukler)
    {
        if (!eklenenCozunurlukler.Contains(secenek))
        {
            secenekler.Add(secenek);
            
            // Yeni bir Resolution oluştur
            Resolution yeniCozunurluk = new Resolution();
            yeniCozunurluk.width = width;
            yeniCozunurluk.height = height;
            yeniCozunurluk.refreshRate = 60; // Varsayılan refresh rate
            
            filtrelenmisListe.Add(yeniCozunurluk);
            eklenenCozunurlukler.Add(secenek);
        }
    }

    // Dropdown'dan çözünürlük değiştirildiğinde çağrılır
    public void CozunurlukDegistir(int cozunurlukIndex)
    {
        Resolution seciliCozunurluk = filtrelenmisListe[cozunurlukIndex];
        Screen.SetResolution(seciliCozunurluk.width, seciliCozunurluk.height, Screen.fullScreen);
        
        Debug.Log("Çözünürlük değiştirildi: " + seciliCozunurluk.width + " x " + seciliCozunurluk.height);
    }

    // Tam ekran modunu aç/kapat
    public void TamEkranDegistir(bool tamEkran)
    {
        Screen.fullScreen = tamEkran;
        Debug.Log("Tam ekran modu: " + (tamEkran ? "Açık" : "Kapalı"));
    }

    // Ayarlar panelini aç
    public void AyarlariAc()
    {
        if (ayarlarPanel != null)
            ayarlarPanel.SetActive(true);
    }

    // Ayarlar panelini kapat
    public void AyarlariKapat()
    {
        if (ayarlarPanel != null)
            ayarlarPanel.SetActive(false);
    }
}
