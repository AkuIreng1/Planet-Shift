using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// Pintu geser yang berdiri sendiri (terpisah dari koridor).
/// Cara buka: tekan E, atau otomatis saat objek ber-tag "Player" masuk ke trigger,
/// atau panggil Open() / Close() / Toggle() dari script / UnityEvent / tombol lain.
public class SlidingDoor : MonoBehaviour
{
    [Header("Bagian yang bergerak")]
    public Transform leaf;                                   // daun pintu (Door_Leaf)
    public Vector3 openOffset = new Vector3(0f, 6f, 0f);     // arah & jarak buka (lokal), default geser ke atas
    public float speed = 4f;                                 // unit per detik

    [Header("Cara membuka")]
    public bool autoOpenOnPlayer = true;                     // buka otomatis saat Player mendekat (trigger di objek ini)
    public bool allowKey = true;                             // tombol E untuk buka/tutup
    public bool keyNeedsPlayerNearby = true;                 // tombol E hanya bekerja bila Player ada di dekat pintu
    public bool startOpen = false;

    public bool IsOpen { get; private set; }

    Vector3 closedPos;
    bool playerNear;

    void Awake()
    {
        if (leaf != null) closedPos = leaf.localPosition;
        IsOpen = startOpen;
        if (leaf != null && startOpen) leaf.localPosition = closedPos + openOffset;
    }

    void Update()
    {
        if (leaf == null) return;
        if (allowKey && (!keyNeedsPlayerNearby || playerNear) && KeyPressed()) Toggle();
        Vector3 target = IsOpen ? closedPos + openOffset : closedPos;
        leaf.localPosition = Vector3.MoveTowards(leaf.localPosition, target, speed * Time.deltaTime);
    }

    public void Open()   { IsOpen = true; }
    public void Close()  { IsOpen = false; }
    public void Toggle() { IsOpen = !IsOpen; }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = true;
        if (autoOpenOnPlayer) Open();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = false;
        if (autoOpenOnPlayer) Close();
    }

    static bool KeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}
