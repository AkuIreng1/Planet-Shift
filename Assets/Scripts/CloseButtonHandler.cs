using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables; // Namespace untuk XRI 3.x

public class CloseButtonHandler : MonoBehaviour
{
    private XRBaseInteractable interactable;

    void Awake()
    {
        // Mendapatkan komponen XR Interactable yang menempel di tombol ini
        interactable = GetComponent<XRBaseInteractable>();
    }

    void OnEnable()
    {
        // Mendaftarkan fungsi saat tombol dipilih/diklik menggunakan laser VR
        if (interactable != null)
        {
            interactable.selectEntered.AddListener(OnCloseTriggered);
        }
    }

    void OnDisable()
    {
        // Menghapus listener saat objek dimatikan untuk mencegah memory leak
        if (interactable != null)
        {
            interactable.selectEntered.RemoveListener(OnCloseTriggered);
        }
    }

    private void OnCloseTriggered(SelectEnterEventArgs args)
    {
        // Memanggil fungsi ClosePanel dari HologramUIManager secara otomatis
        if (HologramUIManager.Instance != null)
        {
            HologramUIManager.Instance.ClosePanel();
        }
    }
}