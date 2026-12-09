using System.Collections;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [Header("Referensi Pemain & Titik Kamera")]
    public Transform xrOrigin;
    public Transform menuViewPoint;
    public Transform gameplayViewPoint;

    [Header("Pengaturan Transisi ke Gameplay")]
    public bool smoothTransition = true;
    public float transitionDuration = 1.2f;

    [Header("Referensi UI & Slot Matahari")]
    public GameObject mainMenuCanvas;
    public GameObject objectiveHUDCanvas;
    [Tooltip("Masukkan objek slot orbit Matahari (MatahariHolo).")]
    public GameObject sunSlot;
    [Tooltip("Opsional: Masukkan objek Matahari untuk memastikan tetap aktif saat mulai.")]
    public GameObject sunObject;

    private bool isGameStarted = false;

    void Start()
    {
        if (xrOrigin != null && menuViewPoint != null)
        {
            xrOrigin.position = menuViewPoint.position;
            xrOrigin.rotation = menuViewPoint.rotation;
        }

        if (mainMenuCanvas != null) mainMenuCanvas.SetActive(true);
        if (objectiveHUDCanvas != null) objectiveHUDCanvas.SetActive(false);
        if (sunSlot != null) sunSlot.SetActive(false);
        if (sunObject != null) sunObject.SetActive(true);
    }

    public void StartGame()
    {
        if (isGameStarted) return;
        isGameStarted = true;

        if (mainMenuCanvas != null)
        {
            mainMenuCanvas.SetActive(false);
        }

        if (objectiveHUDCanvas != null)
        {
            objectiveHUDCanvas.SetActive(true);
        }

        // Sembunyikan ke-8 planet, orbit planet, dan ProgressPanel sampai Matahari terpasang
        SunUnlockManager unlockManager = FindAnyObjectByType<SunUnlockManager>();
        if (unlockManager != null)
        {
            unlockManager.PrepareSunMission();
        }

        // Aktifkan hanya Matahari dan slot orbit Matahari
        if (sunObject != null) sunObject.SetActive(true);
        if (sunSlot != null) sunSlot.SetActive(true);

        FindAnyObjectByType<ObjectiveUIManager>()?.UpdateObjective("OBJEKTIF: Letakkan Matahari di pusat tata surya.", true);

        if (xrOrigin != null && gameplayViewPoint != null)
        {
            if (smoothTransition)
            {
                StartCoroutine(MovePlayerToGameplay());
            }
            else
            {
                xrOrigin.position = gameplayViewPoint.position;
                xrOrigin.rotation = gameplayViewPoint.rotation;
            }
        }
    }

    private IEnumerator MovePlayerToGameplay()
    {
        Vector3 startPos = xrOrigin.position;
        Quaternion startRot = xrOrigin.rotation;
        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / transitionDuration);
            xrOrigin.position = Vector3.Lerp(startPos, gameplayViewPoint.position, t);
            xrOrigin.rotation = Quaternion.Slerp(startRot, gameplayViewPoint.rotation, t);
            yield return null;
        }

        xrOrigin.position = gameplayViewPoint.position;
        xrOrigin.rotation = gameplayViewPoint.rotation;
    }
}