using UnityEngine;

public class RoomContentManager : MonoBehaviour
{
    [Header("Dépendances")]
    [Tooltip("Glissez ici le GameObject qui contient le SpatialAnchorManager")]
    [SerializeField] private SpatialAnchorManager anchorManager;

    [Header("Préfabriqués 3D")]
    [SerializeField] private GameObject classeDeskPrefab;
    [SerializeField] private GameObject cantineTablePrefab;
    // Ajoutez d'autres préfabriqués pour le Foyer, le Bureau, etc.

    // OnEnable est appelé quand le script est activé
    void OnEnable()
    {
        // On s'abonne à l'événement (on branche notre écouteur)
        if (anchorManager != null)
        {
            anchorManager.OnAnchorReady += SpawnRoomContent;
        }
    }

    // OnDisable est appelé quand le script est désactivé ou détruit
    void OnDisable()
    {
        // On se désabonne TOUJOURS pour éviter les erreurs (fuites de mémoire)
        if (anchorManager != null)
        {
            anchorManager.OnAnchorReady -= SpawnRoomContent;
        }
    }

    /// <summary>
    /// Cette fonction est déclenchée automatiquement par le SpatialAnchorManager.
    /// </summary>
    private void SpawnRoomContent(SpatialAnchorManager.RoomType roomType, Vector3 anchorPosition)
    {
        Debug.Log($"[RoomContentManager] Apparition du contenu pour la salle : {roomType}");

        // Selon le type de salle, on fait apparaître des objets différents
        switch (roomType)
        {
            case SpatialAnchorManager.RoomType.Classe:
                SpawnClasse(anchorPosition);
                break;

            case SpatialAnchorManager.RoomType.Cantine:
                SpawnCantine(anchorPosition);
                break;

            case SpatialAnchorManager.RoomType.Foyer:
                // SpawnFoyer(anchorPosition);
                break;

            case SpatialAnchorManager.RoomType.Bureau:
                // SpawnBureau(anchorPosition);
                break;
        }
    }

    // --- Fonctions de placement ---

    private void SpawnClasse(Vector3 center)
    {
        // Exemple : On place un bureau à 1 mètre à droite de l'ancre
        Vector3 deskPosition = center + new Vector3(1f, 0f, 0f); 
        Instantiate(classeDeskPrefab, deskPosition, Quaternion.identity);

        // On peut en placer plusieurs ! Un tableau à 2 mètres devant...
        // Vector3 boardPosition = center + new Vector3(0f, 0f, 2f);
        // Instantiate(boardPrefab, boardPosition, Quaternion.identity);
    }

    private void SpawnCantine(Vector3 center)
    {
        // Exemple : On place une table exactement sur l'ancre
        Instantiate(cantineTablePrefab, center, Quaternion.identity);
    }
}