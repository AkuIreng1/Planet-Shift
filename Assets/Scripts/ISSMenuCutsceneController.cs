using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;

public class ISSMenuCutsceneController : MonoBehaviour
{
    [Header("Referensi Astronot & Kabin ISS")]
    public Transform xrOrigin;
    public Transform startCabinPoint;
    public Transform exitTargetPoint;
    public GameObject mainMenuCanvas;

    [Header("Referensi Controller Tangan VR (Opsional)")]
    public GameObject leftControllerObject;
    public GameObject rightControllerObject;
    public InputActionAsset xriInputActions;

    [Header("Pintu Airlock & Efek Dramatis")]
    public Transform leftDoor;
    public Transform rightDoor;
    [Tooltip("Jeda waktu (detik) setelah tombol mulai ditekan sebelum pintu mulai bergerak")]
    public float delayBeforeDoorOpens = 1.2f;
    [Tooltip("Otomatis menghitung jarak geser penuh berdasarkan lebar Scale X pintu")]
    public bool autoCalculateSlideDistance = true;
    [Tooltip("Tambahan jarak agar daun pintu masuk sepenuhnya ke balik dinding")]
    public float extraClearance = 0.05f;
    public float doorSlideDistance = 2.05f;
    [Tooltip("Total durasi pintu terbuka penuh (dibuat lebih lambat agar terasa berat & dramatis)")]
    public float doorOpenDuration = 2.6f;

    [Header("Pengaturan Gerak Keluar & Transisi")]
    [Tooltip("Jeda sejenak setelah pintu terbuka penuh sebelum astronot melayang keluar")]
    public float delayBeforeFloatOut = 0.4f;
    public float floatOutDuration = 3.0f;
    public CanvasGroup warpFadeCanvasGroup;
    public string gameplaySceneName = "Planet Shift";

    [Header("1. Audio Ambiance / Latar (Loop)")]
    [Tooltip("AudioSource khusus untuk suara latar/ambiance (diputar loop)")]
    public AudioSource ambianceSource;
    [Tooltip("Cocok diisi: 'deep space'")]
    public AudioClip deepSpaceAmbianceClip;
    [Range(0f, 1f)]
    public float ambianceVolume = 0.5f;

    [Header("2. Audio Interaksi UI Menu (Opsional)")]
    [Tooltip("AudioSource untuk efek suara tombol & hologram menu")]
    public AudioSource sfxSource;
    [Tooltip("Cocok diisi: 'hologram_layer3d_open' (diputar saat menu muncul/reset)")]
    public AudioClip menuHologramOpenClip;
    [Tooltip("Cocok diisi: 'ui_button_hover' (panggil PlayButtonHoverSound pada EventTrigger PointerEnter)")]
    public AudioClip uiButtonHoverClip;
    [Tooltip("Cocok diisi: 'ui_button_click' atau 'ui_button_hover_click' (diputar saat tombol ditekan)")]
    public AudioClip uiButtonClickClip;

    [Header("3. Audio Cutscene Pintu Airlock & Melayang Keluar")]
    [Tooltip("Cocok diisi: 'planet_orbit_lock_correct' (suara mekanis/kunci airlock lepas saat delay)")]
    public AudioClip airlockUnlockClip;
    [Tooltip("Cocok diisi: 'hologram_layer3d_open 1' atau suara pintu hidrolik bergeser")]
    public AudioClip airlockOpenClip;
    [Tooltip("Cocok diisi: 'sun_ignited_system_unlock' atau 'cosmic_crystal_reward' (efek dorongan/warp ke luar angkasa)")]
    public AudioClip thrusterWhooshClip;

    private bool isCutscenePlaying = false;
    private Vector3 leftDoorClosedPos;
    private Vector3 rightDoorClosedPos;

    void Awake()
    {
        if (leftDoor != null) leftDoorClosedPos = leftDoor.localPosition;
        if (rightDoor != null) rightDoorClosedPos = rightDoor.localPosition;
    }

    void Start()
    {
        StartCoroutine(InitializeMenuAfterXRFrame());
    }

    private IEnumerator InitializeMenuAfterXRFrame()
    {
        ResetMenuState();
        yield return null;
        ResetMenuState();
    }

    public void ResetMenuState()
    {
        isCutscenePlaying = false;
        Time.timeScale = 1f;

        if (xrOrigin == null)
        {
            GameObject foundRig = GameObject.Find("XR Origin (XR Rig)");
            if (foundRig != null) xrOrigin = foundRig.transform;
        }

        // 1. Reset XR Interaction Simulator di DontDestroyOnLoad
        XRInteractionSimulator[] simulators = FindObjectsByType<XRInteractionSimulator>(FindObjectsInactive.Include);
        foreach (var sim in simulators)
        {
            sim.enabled = false;
            sim.enabled = true;
        }

        // 2. Pindahkan XR Origin & Main Camera tepat ke dalam kabin ISS
        if (xrOrigin != null)
        {
            CharacterController cc = xrOrigin.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            Vector3 targetPos = startCabinPoint != null ? startCabinPoint.position : new Vector3(0f, 0.25f, 0.5f);
            Quaternion targetRot = startCabinPoint != null ? startCabinPoint.rotation : Quaternion.identity;

            xrOrigin.position = targetPos;
            xrOrigin.rotation = targetRot;

            Transform cameraOffset = xrOrigin.Find("Camera Offset");
            if (cameraOffset != null)
            {
                cameraOffset.localPosition = Vector3.zero;
                cameraOffset.localRotation = Quaternion.identity;

                Transform mainCam = cameraOffset.Find("Main Camera");
                if (mainCam != null)
                {
                    mainCam.localPosition = new Vector3(0f, 1.36f, 0f);
                    mainCam.localRotation = Quaternion.identity;
                }
            }

            if (cc != null) cc.enabled = true;
        }

        // 3. Tutup pintu airlock & tampilkan UI menu utama
        if (leftDoor != null) leftDoor.localPosition = leftDoorClosedPos;
        if (rightDoor != null) rightDoor.localPosition = rightDoorClosedPos;

        if (mainMenuCanvas != null)
        {
            mainMenuCanvas.SetActive(true);
            if (sfxSource != null && menuHologramOpenClip != null)
                sfxSource.PlayOneShot(menuHologramOpenClip);
        }

        if (warpFadeCanvasGroup != null) warpFadeCanvasGroup.alpha = 0f;

        // 4. Putar ulang audio ambiance luar angkasa secara loop
        StartCabinAmbiance();

        // 5. Aktifkan kembali kedua controller VR
        RestoreVRControllers();
    }

    private void StartCabinAmbiance()
    {
        if (ambianceSource == null) return;

        if (deepSpaceAmbianceClip != null)
            ambianceSource.clip = deepSpaceAmbianceClip;

        if (ambianceSource.clip != null)
        {
            ambianceSource.loop = true;
            ambianceSource.volume = ambianceVolume;
            if (!ambianceSource.isPlaying)
                ambianceSource.Play();
        }
    }

    // Fungsi publik untuk dipanggil dari EventTrigger (PointerEnter) pada tombol UI VR
    public void PlayButtonHoverSound()
    {
        if (sfxSource != null && uiButtonHoverClip != null)
            sfxSource.PlayOneShot(uiButtonHoverClip);
    }

    // Fungsi publik untuk dipanggil pada tombol UI selain tombol Mulai (misal: Settings / Exit)
    public void PlayButtonClickSound()
    {
        if (sfxSource != null && uiButtonClickClip != null)
            sfxSource.PlayOneShot(uiButtonClickClip);
    }

    private void RestoreVRControllers()
    {
        if (xriInputActions != null && !xriInputActions.enabled)
        {
            xriInputActions.Enable();
        }

        InputActionManager[] actionManagers = FindObjectsByType<InputActionManager>(FindObjectsInactive.Include);
        foreach (var manager in actionManagers)
        {
            manager.enabled = false;
            manager.enabled = true;
        }

        XRInputModalityManager[] modalityManagers = FindObjectsByType<XRInputModalityManager>(FindObjectsInactive.Include);
        foreach (var modality in modalityManagers)
        {
            modality.enabled = false;
            modality.enabled = true;
        }

        if (leftControllerObject != null) leftControllerObject.SetActive(true);
        if (rightControllerObject != null) rightControllerObject.SetActive(true);
    }

    public void StartMissionCutscene()
    {
        if (isCutscenePlaying) return;
        isCutscenePlaying = true;

        // Putar suara klik tombol saat tombol Mulai ditekan
        if (sfxSource != null && uiButtonClickClip != null)
            sfxSource.PlayOneShot(uiButtonClickClip);

        StartCoroutine(PlayExitISSSequence());
    }

    private IEnumerator PlayExitISSSequence()
    {
        // Sembunyikan menu UI begitu tombol ditekan
        if (mainMenuCanvas != null)
            mainMenuCanvas.SetActive(false);

        // Putar suara mekanis/pengunci airlock lepas saat masa tunggu
        if (sfxSource != null && airlockUnlockClip != null)
            sfxSource.PlayOneShot(airlockUnlockClip);

        // --- TAHAP 1: DELAY SEBELUM PINTU BERGERAK ---
        if (delayBeforeDoorOpens > 0f)
            yield return new WaitForSeconds(delayBeforeDoorOpens);

        // --- TAHAP 2: PINTU TERBUKA SECARA DRAMATIS ---
        if (sfxSource != null && airlockOpenClip != null)
            sfxSource.PlayOneShot(airlockOpenClip);

        float leftDistance = (autoCalculateSlideDistance && leftDoor != null)
            ? leftDoor.localScale.x + extraClearance
            : doorSlideDistance;

        float rightDistance = (autoCalculateSlideDistance && rightDoor != null)
            ? rightDoor.localScale.x + extraClearance
            : doorSlideDistance;

        Vector3 leftEnd = leftDoorClosedPos + Vector3.left * leftDistance;
        Vector3 rightEnd = rightDoorClosedPos + Vector3.right * rightDistance;

        float elapsed = 0f;
        while (elapsed < doorOpenDuration)
        {
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.Clamp01(elapsed / doorOpenDuration);

            float curveT;
            float shakeOffset = 0f;

            if (normalizedTime < 0.14f)
            {
                float unsealT = normalizedTime / 0.14f;
                curveT = Mathf.SmoothStep(0f, 0.06f, unsealT);
                shakeOffset = Mathf.Sin(normalizedTime * 160f) * 0.008f * (1f - unsealT);
            }
            else if (normalizedTime < 0.22f)
            {
                curveT = 0.06f;
            }
            else
            {
                float mainSlideT = (normalizedTime - 0.22f) / 0.78f;
                float eased = mainSlideT * mainSlideT * (3f - 2f * mainSlideT);
                curveT = Mathf.Lerp(0.06f, 1f, eased);
            }

            if (leftDoor != null)
                leftDoor.localPosition = Vector3.Lerp(leftDoorClosedPos, leftEnd, curveT) + new Vector3(shakeOffset, 0f, 0f);

            if (rightDoor != null)
                rightDoor.localPosition = Vector3.Lerp(rightDoorClosedPos, rightEnd, curveT) - new Vector3(shakeOffset, 0f, 0f);

            yield return null;
        }

        if (leftDoor != null) leftDoor.localPosition = leftEnd;
        if (rightDoor != null) rightDoor.localPosition = rightEnd;

        // --- TAHAP 3: JEDA SEJENAK MENATAP LUAR ANGKASA LALU MELAYANG KELUAR ---
        if (delayBeforeFloatOut > 0f)
            yield return new WaitForSeconds(delayBeforeFloatOut);

        if (sfxSource != null && thrusterWhooshClip != null)
            sfxSource.PlayOneShot(thrusterWhooshClip);

        Vector3 startPos = xrOrigin != null ? xrOrigin.position : new Vector3(0f, 0.25f, 0.5f);
        Vector3 endPos = exitTargetPoint != null ? exitTargetPoint.position : startPos + Vector3.forward * 6f;
        float initialAmbianceVol = ambianceSource != null ? ambianceSource.volume : ambianceVolume;

        elapsed = 0f;
        while (elapsed < floatOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / floatOutDuration);

            if (xrOrigin != null)
                xrOrigin.position = Vector3.Lerp(startPos, endPos, t);

            if (ambianceSource != null && ambianceSource.isPlaying)
                ambianceSource.volume = Mathf.Lerp(initialAmbianceVol, 0f, t);

            if (warpFadeCanvasGroup != null && t > 0.65f)
            {
                float fadeT = (t - 0.65f) / 0.35f;
                warpFadeCanvasGroup.alpha = Mathf.Clamp01(fadeT);
            }

            yield return null;
        }

        if (ambianceSource != null)
            ambianceSource.Stop();

        if (warpFadeCanvasGroup != null)
            warpFadeCanvasGroup.alpha = 1f;

        SceneManager.LoadSceneAsync(gameplaySceneName, LoadSceneMode.Single);
    }
}