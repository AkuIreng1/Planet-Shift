using UnityEngine;

[CreateAssetMenu(fileName = "NewCelestialBody", menuName = "GravityShift/Celestial Body")]
public class CelestialBodyDefinition : ScriptableObject


{
    [Header("Visual Lapisan 3D")]
    public GameObject layer3DPrefab;
    [Header("Identitas Objek")]
    public int bodyID; // 0 = Matahari, 1 = Merkurius, 2 = Venus, dst.
    public string bodyName;

    [Header("Data Utama (Hologram UI)")]
    public string radius;
    public string temperature; // Suhu
    public string orbitalPeriod; // Periode orbit
    public string bodyType; // Jenis planet (cth: kebumian/gas)

    [Header("Data Fisika")]
    public string mass; // Massa
    public string gravity; // Gravitasi
    public string distanceFromSun; // Jarak dari Matahari
    public string rotationPeriod; // Rotasi (1 hari)
    public string moonsCount; // Jumlah bulan/satelit

    [Header("Informasi Ekstra")]
    public string atmosphereComposition; // Atmosfer / komposisi

    [TextArea(2, 3)]
    public string additionalFacts; // Fakta tambahan

    [TextArea(3, 5)]
    public string uniqueDescription; // Deskripsi paragraf di bawah (Planet terkecil...)
}