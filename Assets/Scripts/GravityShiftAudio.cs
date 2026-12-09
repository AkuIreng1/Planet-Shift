using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GravityShiftAudio : MonoBehaviour
{
    public static GravityShiftAudio Instance { get; private set; }

    [Header("SFX Interaksi Orbit & Hologram")]
    [Tooltip("Bunyi saat planet diletakkan ke slot orbit yang BENAR.")]
    public AudioSource orbitLockSound;
    [Tooltip("Bunyi saat planet diletakkan ke slot orbit yang SALAH.")]
    public AudioSource orbitWrongSound;
    [Tooltip("Bunyi saat panel data hologram planet terbuka.")]
    public AudioSource hologramOpenSound;

    [Header("SFX Tombol UI (Otomatis ke Semua Button)")]
    public AudioSource uiClickSound;
    public AudioSource uiHoverSound;
    public bool autoHookAllUIButtons = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        if (autoHookAllUIButtons)
        {
            HookAllButtonsInScene();
        }
    }

    public void HookAllButtonsInScene()
    {
        Button[] allButtons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (Button btn in allButtons)
        {
            if (btn == null || btn.GetComponent<UIButtonSoundMarker>() != null) continue;

            btn.gameObject.AddComponent<UIButtonSoundMarker>();
            btn.onClick.AddListener(PlayUIClick);

            EventTrigger trigger = btn.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = btn.gameObject.AddComponent<EventTrigger>();
            }

            EventTrigger.Entry enterEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerEnter
            };
            enterEntry.callback.AddListener(_ => PlayUIHover());
            trigger.triggers.Add(enterEntry);
        }
    }

    public void PlayOrbitLock()
    {
        if (orbitLockSound != null) orbitLockSound.Play();
    }

    public void PlayOrbitWrong()
    {
        if (orbitWrongSound != null) orbitWrongSound.Play();
    }

    public void PlayHologramOpen()
    {
        if (hologramOpenSound != null) hologramOpenSound.Play();
    }

    public void PlayUIClick()
    {
        if (uiClickSound != null) uiClickSound.Play();
    }

    public void PlayUIHover()
    {
        if (uiHoverSound != null) uiHoverSound.Play();
    }

    private class UIButtonSoundMarker : MonoBehaviour { }
}
