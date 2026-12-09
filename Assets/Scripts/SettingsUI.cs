using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsUI : MonoBehaviour
{
    [Header("Panel UI Menu")]
    public GameObject settingsPanel;
    public GameObject quitConfirmPanel;

    [Header("Kontrol Audio")]
    public Slider masterVolumeSlider;
    public TextMeshProUGUI volumePercentageText;

    private const string VolumePrefKey = "GravityShift_MasterVolume";

    void Start()
    {
        // Sembunyikan panel Settings dan Konfirmasi Quit di awal
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (quitConfirmPanel != null) quitConfirmPanel.SetActive(false);

        // Muat volume tersimpan (default 100%)
        float savedVolume = PlayerPrefs.GetFloat(VolumePrefKey, 1f);
        AudioListener.volume = savedVolume;

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = savedVolume;
            masterVolumeSlider.onValueChanged.RemoveAllListeners();
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        UpdateVolumeLabel(savedVolume);
    }

    public void SetMasterVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumePrefKey, value);
        PlayerPrefs.Save();
        UpdateVolumeLabel(value);
    }

    private void UpdateVolumeLabel(float value)
    {
        if (volumePercentageText != null)
        {
            int percent = Mathf.RoundToInt(value * 100f);
            volumePercentageText.text = $"Volume Audio: {percent}%";
        }
    }

    // Hubungkan ke tombol PENGATURAN di Menu Utama
    public void OpenSettings()
    {
        if (quitConfirmPanel != null) quitConfirmPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    // Hubungkan ke tombol KEMBALI di dalam SettingsPanel
    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    // Hubungkan ke tombol KELUAR di Menu Utama
    public void OpenQuitConfirmation()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (quitConfirmPanel != null) quitConfirmPanel.SetActive(true);
    }

    // Hubungkan ke tombol BATAL di dalam QuitConfirmPanel
    public void CloseQuitConfirmation()
    {
        if (quitConfirmPanel != null) quitConfirmPanel.SetActive(false);
    }

    // Hubungkan ke tombol YA, KELUAR di dalam QuitConfirmPanel
    public void ConfirmQuitApplication()
    {
        Debug.Log("Aplikasi ditutup oleh pengguna.");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}