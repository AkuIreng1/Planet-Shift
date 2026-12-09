using UnityEngine;

public class SkydomeRotator : MonoBehaviour
{
    [Header("Pengaturan Rotasi Angkasa")]
    [Tooltip("Kecepatan putaran bintang. Gunakan angka kecil agar tidak membuat pusing di VR.")]
    public float rotationSpeed = 0.5f;

    void Update()
    {
        // Memutar sphere perlahan pada sumbu vertikal (Y) setiap frame
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}