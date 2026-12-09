using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlanetLayer3DViewer : MonoBehaviour
{
    [Header("Referensi Anchor & UI")]
    public Transform layerSpawnAnchor;
    public TextMeshProUGUI layerLegendText;
    public GameObject layerInfoContainer;

    [Header("Pengaturan Visual & Rotasi")]
    public bool showAutomaticallyOnSelect = true;
    public float rotationSpeed = 25f;

    private GameObject currentSpawnedModel;
    private CelestialBodyDefinition lastSelectedBody;

    void Update()
    {
        // Putar model irisan 3D secara perlahan pada sumbu kutubnya
        if (currentSpawnedModel != null && currentSpawnedModel.activeInHierarchy)
        {
            currentSpawnedModel.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }

    public void ShowLayersForBody(CelestialBodyDefinition bodyData)
    {
        ClearCurrentLayers();
        lastSelectedBody = bodyData;

        if (bodyData == null || layerSpawnAnchor == null)
            return;

        if (bodyData.layer3DPrefab == null)
        {
            if (layerLegendText != null)
                layerLegendText.text = $"Struktur lapisan 3D untuk {bodyData.bodyName} belum tersedia.";
            return;
        }

        if (showAutomaticallyOnSelect)
        {
            SpawnLayerModel(bodyData);
        }
    }

    private void SpawnLayerModel(CelestialBodyDefinition bodyData)
    {
        currentSpawnedModel = Instantiate(bodyData.layer3DPrefab, layerSpawnAnchor);
        currentSpawnedModel.transform.localPosition = Vector3.zero;
        // Pertahankan kemiringan irisan 90 derajat bawaan prefab
        currentSpawnedModel.transform.localRotation = bodyData.layer3DPrefab.transform.localRotation;
        currentSpawnedModel.transform.localScale = Vector3.one;

        // Hapus collider agar model 3D tidak menghalangi laser pointer VR
        Collider[] colliders = currentSpawnedModel.GetComponentsInChildren<Collider>(true);
        foreach (Collider col in colliders)
        {
            Destroy(col);
        }

        if (layerInfoContainer != null)
            layerInfoContainer.SetActive(true);

        UpdateLegendText(bodyData);
    }

    private void UpdateLegendText(CelestialBodyDefinition bodyData)
    {
        if (layerLegendText == null || currentSpawnedModel == null)
            return;

        List<string> layerNames = new List<string>();
        // Urutkan dari lapisan terluar ke inti terdalam
        for (int i = currentSpawnedModel.transform.childCount - 1; i >= 0; i--)
        {
            string cleanName = currentSpawnedModel.transform.GetChild(i).name.Replace("_", " ");
            layerNames.Add(cleanName);
        }

        layerLegendText.text = $"<b>Struktur {bodyData.bodyName} (Luar → Dalam):</b>\n" +
                               string.Join("  •  ", layerNames);
    }

    public void ClearCurrentLayers()
    {
        if (currentSpawnedModel != null)
        {
            Destroy(currentSpawnedModel);
            currentSpawnedModel = null;
        }

        if (layerLegendText != null)
            layerLegendText.text = "";

        if (layerInfoContainer != null)
            layerInfoContainer.SetActive(false);
    }
}
