using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class SpatialAnchorManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject infoPanelPrefab;

    [Header("UI Sélection")]
    [SerializeField] private GameObject roomSelectionUI;

    public enum RoomType { Classe, Cantine, Foyer, Bureau }

    void Start()
    {
        LoadSavedAnchors();
    }

    // Appelé par les boutons UI
    public void PlaceAnchor(int roomTypeIndex)
    {
        RoomType type = (RoomType)roomTypeIndex;

        // Position devant l'utilisateur
        Vector3 position = Camera.main.transform.position
                         + Camera.main.transform.forward * 1.5f;
        Quaternion rotation = Quaternion.LookRotation(
            Camera.main.transform.forward * -1, Vector3.up
        );

        // Crée le panneau
        GameObject panel = Instantiate(infoPanelPrefab, position, rotation);

        // Ajoute l'ancre spatiale
        OVRSpatialAnchor anchor = panel.AddComponent<OVRSpatialAnchor>();

        // Met le bon label
        TextMeshProUGUI text = panel.GetComponentInChildren<TextMeshProUGUI>();
        if (text) text.text = type.ToString();

        // Sauvegarde
        SaveAnchor(anchor, type);

        // Cache le menu
        if (roomSelectionUI) roomSelectionUI.SetActive(false);
    }

    private async void SaveAnchor(OVRSpatialAnchor anchor, RoomType type)
    {
        // Attend que l'ancre soit créée
        while (!anchor.Created) await System.Threading.Tasks.Task.Yield();

        // Sauvegarde avec la nouvelle API
        var result = await anchor.SaveAnchorAsync();

        if (result.Success)
        {
            Debug.Log($">>> Ancre {type} sauvegardée : {anchor.Uuid}");
            string key = "Anchor_" + type.ToString();
            PlayerPrefs.SetString(key, anchor.Uuid.ToString());
            PlayerPrefs.Save();
        }
        else
        {
            Debug.LogError($">>> Échec sauvegarde {type}");
        }
    }

    private void LoadSavedAnchors()
    {
        foreach (RoomType type in System.Enum.GetValues(typeof(RoomType)))
        {
            string key = "Anchor_" + type.ToString();
            if (!PlayerPrefs.HasKey(key)) continue;

            string uuidString = PlayerPrefs.GetString(key);
            System.Guid uuid = new System.Guid(uuidString);

            Debug.Log($">>> Chargement ancre {type} : {uuid}");

            // Nouvelle API : LoadUnboundAnchorsAsync
            LoadAnchorAsync(uuid, type);
        }
    }

    private async void LoadAnchorAsync(System.Guid uuid, RoomType type)
    {
        var unboundAnchors = new List<OVRSpatialAnchor.UnboundAnchor>();

        var result = await OVRSpatialAnchor.LoadUnboundAnchorsAsync(
            new List<System.Guid> { uuid },
            unboundAnchors
        );

        if (!result.Success || unboundAnchors.Count == 0)
        {
            Debug.LogError($">>> Impossible de charger {type}");
            return;
        }

        foreach (var unbound in unboundAnchors)
        {
            RestoreAnchor(unbound, type);
        }
    }

    private async void RestoreAnchor(
        OVRSpatialAnchor.UnboundAnchor unbound, RoomType type)
    {
        bool success = await unbound.LocalizeAsync();
        if (!success)
        {
            Debug.LogError($">>> Impossible de localiser {type}");
            return;
        }

        GameObject panel = Instantiate(infoPanelPrefab);
        OVRSpatialAnchor anchor = panel.AddComponent<OVRSpatialAnchor>();
        unbound.BindTo(anchor);

        TextMeshProUGUI text = panel.GetComponentInChildren<TextMeshProUGUI>();
        if (text) text.text = type.ToString();

        Debug.Log($">>> Ancre {type} restaurée !");
    }
}