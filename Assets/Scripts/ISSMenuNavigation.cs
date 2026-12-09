using UnityEngine;
using UnityEngine.UI;

public class ISSMenuNavigation : MonoBehaviour
{
    [Header("Panel Menu Utama & Pop-up")]
    public GameObject mainPanel;
    public GameObject settingsPanel;
    public GameObject quitConfirmPanel;

    [Header("Pengaturan Audio (Opsional)")]
    public Slider volumeSlider;

    void Start()
    {
        ShowMainMenu();

        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }
    }

    public void ShowMainMenu()
    {
        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (quitConfirmPanel != null) quitConfirmPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (quitConfirmPanel != null) quitConfirmPanel.SetActive(false);
    }

    public void OpenQuitConfirm()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (quitConfirmPanel != null) quitConfirmPanel.SetActive(true);
    }

    public void SetMasterVolume(float value)
    {
        AudioListener.volume = value;
    }

    public void ConfirmQuitGame()
    {
        Debug.Log("Keluar dari simulasi Planet Shift.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_ANDROID
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            currentActivity.Call("finish");
        }
        Application.Quit();
#else
        Application.Quit();
#endif
    }
}