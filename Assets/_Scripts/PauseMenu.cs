using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yönetimi için gerekli

public class PauseMenu : MonoBehaviour
{
    // Diğer scriptlerden erişip oyunun durup durmadığını kontrol etmek için
    public static bool GameIsPaused = false;

    // Unity arayüzünde oluşturduğumuz Panel'i buraya sürükleyeceğiz
    public GameObject pauseMenuUI;

    void Update()
    {
        // ESC tuşuna basılınca ne olacağını kontrol et
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume(); // Zaten durmuşsa devam et
            }
            else
            {
                Pause(); // Çaloşıyorsa durdur
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false); // Menüyü gizle
        Time.timeScale = 1f;          // Zamanı normal akışına (1) döndür
        GameIsPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);  // Menüyü aç
        Time.timeScale = 0f;          // Zamanı durdur (0). Fizik ve animasyonlar donar.
        GameIsPaused = true;
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan çıkılıyor..."); // Editörde çıkışı göremeyiz, bu log ile anlarız.
        Application.Quit();
    }
}   