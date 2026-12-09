using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GravityTractor : MonoBehaviour
{
    [Header("Referensi XR")]
    public XRRayInteractor rayInteractor;
    public InputActionReference triggerAction;
    public Transform holdPoint;

    [Header("Pengaturan Tarikan")]
    public float pullSpeed = 5f;

    private CelestialBodyController currentlyHeldBody;

    void OnEnable()
    {
        if (triggerAction != null)
        {
            triggerAction.action.started += OnTriggerPressed;
            triggerAction.action.canceled += OnTriggerReleased;
        }
    }

    void OnDisable()
    {
        if (triggerAction != null)
        {
            triggerAction.action.started -= OnTriggerPressed;
            triggerAction.action.canceled -= OnTriggerReleased;
        }
    }

    private void OnTriggerPressed(InputAction.CallbackContext context)
    {
        if (rayInteractor == null) return;

        RaycastHit hit;
        if (rayInteractor.TryGetCurrent3DRaycastHit(out hit))
        {
            CelestialBodyController planet = hit.collider.GetComponent<CelestialBodyController>();
            if (planet != null && !planet.isLocked)
            {
                currentlyHeldBody = planet;
                // Matikan collider sementara agar laser tembus
                currentlyHeldBody.GetComponent<Collider>().enabled = false;
            }
        }
    }

    private void OnTriggerReleased(InputAction.CallbackContext context)
    {
        if (currentlyHeldBody != null)
        {
            OrbitalSlot targetSlot = null;

            if (rayInteractor != null)
            {
                RaycastHit hit;
                // 1. CEK SLOT TERLEBIH DAHULU saat collider planet masih mati
                if (rayInteractor.TryGetCurrent3DRaycastHit(out hit))
                {
                    targetSlot = hit.collider.GetComponent<OrbitalSlot>();
                }
            }

            // 2. NYALAKAN KEMBALI COLLIDER planet setelah pengecekan laser selesai
            currentlyHeldBody.GetComponent<Collider>().enabled = true;

            // 3. PROSES PENEMPATAN BERDASARKAN HASIL CEK
            if (targetSlot != null)
            {
                targetSlot.CheckPlacement(currentlyHeldBody);
            }
            else
            {
                currentlyHeldBody.ReturnToInitialPosition();
            }

            currentlyHeldBody = null;
        }
    }

    void Update()
    {
        if (currentlyHeldBody != null && holdPoint != null)
        {
            currentlyHeldBody.transform.position = Vector3.Lerp(
                currentlyHeldBody.transform.position,
                holdPoint.position,
                Time.deltaTime * pullSpeed
            );
        }
    }
}