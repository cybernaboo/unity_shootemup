using UnityEngine;

public class HeaderBar : MonoBehaviour
{
    [Header("Header Bar Settings")]
    [SerializeField][Range(5f, 30f)] private float headerHeightPercent = 15f;

    private float headerWorldHeight;
    private float headerWorldTop;
    private float playAreaTop;
    private float cameraHeight;

    void Awake()
    {
        CalculateHeaderBounds();
        Debug.Log($"Header Bar: Height={headerWorldHeight:F2}, PlayAreaTop={playAreaTop:F2}");
        Debug.Log($"cameraHeight={cameraHeight:F2}, headerHeightPercent={headerHeightPercent}%");
        Debug.Log($"headerworldtop={headerWorldTop:F2}");
    }

    private void CalculateHeaderBounds()
    {
        if (Camera.main == null) return;

        cameraHeight = Camera.main.orthographicSize * 2f;

        // Calculer la hauteur de la barre en unités monde
        headerWorldHeight = cameraHeight * (headerHeightPercent / 100f);

        // Position du haut de l'écran et du haut de la zone de jeu
        headerWorldTop = Camera.main.orthographicSize;
        playAreaTop = headerWorldTop - headerWorldHeight;
        if (Application.isPlaying)
        {
        }
    }

    public float GetHeaderHeight()
    {
        return headerWorldHeight;
    }

    public float GetPlayAreaTop()
    {
        return playAreaTop;
    }

    public float GetHeaderTop()
    {
        return headerWorldTop;
    }

    public float GetHeaderHeightPercent()
    {
        return headerHeightPercent;
    }

    // Méthode appelée quand les valeurs changent dans l'Inspector
    void OnValidate()
    {
        CalculateHeaderBounds();
    }

    // Dessiner la ligne de séparation dans la scène pour visualiser
    void OnDrawGizmos()
    {
        if (Camera.main == null) return;

        CalculateHeaderBounds();

        Gizmos.color = Color.cyan;
        float cameraWidth = Camera.main.orthographicSize * Camera.main.aspect * 2f;
        Vector3 lineStart = new Vector3(-cameraWidth / 2f, playAreaTop, 0);
        Vector3 lineEnd = new Vector3(cameraWidth / 2f, playAreaTop, 0);
        Gizmos.DrawLine(lineStart, lineEnd);
    }
}
