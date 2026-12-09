using UnityEngine;

public class OrbitalSlot : MonoBehaviour
{
    [Header("Pengaturan Slot")]
    // ID yang harus cocok dengan bodyID di CelestialBodyDefinition
    public int expectedBodyID;
    public bool isOccupied = false;

    // Fungsi untuk memeriksa apakah planet yang masuk adalah planet yang benar
    public bool CheckPlacement(CelestialBodyController planet)
    {
        if (isOccupied) return false; // Tolak jika slot sudah terisi

        // Validasi: Apakah ID planet sama dengan ID yang diminta slot ini?
        if (planet.bodyData != null && planet.bodyData.bodyID == expectedBodyID)
        {
            AcceptPlanet(planet);
            return true;
        }
        else
        {
            GravityShiftAudio.Instance?.PlayOrbitWrong();
            RejectPlanet(planet);
            return false;
        }
    }

    private void AcceptPlanet(CelestialBodyController planet)
    {
        isOccupied = true;
        planet.LockToSlot(this.transform);
        Debug.Log($"BERHASIL: {planet.bodyData.bodyName} menempati orbitnya.");

        // --- BARIS KODE BARU YANG DITAMBAHKAN ---
        // Panggil sistem UI untuk memunculkan data planet ini
        if (HologramUIManager.Instance != null)
        {
            HologramUIManager.Instance.ShowPlanetData(planet.bodyData);
        }
    }

    private void RejectPlanet(CelestialBodyController planet)
    {
        Debug.Log($"SALAH: {planet.bodyData.bodyName} ditolak dari slot ini.");
        planet.ReturnToInitialPosition();

        // Nanti kita akan panggil GameEvents.PlacementRejected di sini untuk memunculkan hint
    }
}