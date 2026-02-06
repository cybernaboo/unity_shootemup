using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI gameTitleText;
    [SerializeField] private TextMeshProUGUI scoreLabel;
    [SerializeField] private TextMeshProUGUI highScoreLabel;
    [SerializeField] private LifeDisplay lifeDisplay;
    [SerializeField] private HeaderBar headerBar; // Référence à la barre d'entête

    [Header("Font Settings")]
    [SerializeField] private TMP_FontAsset arcadeFont; // Police personnalisée (optionnel)

    [Header("Horizontal Positions")]
    [SerializeField] private float titleXPosition = 0f;
    [SerializeField] private float highScoreXPosition = -200f;
    [SerializeField] private float scoreXPosition = 200f;
    [SerializeField] private float livesXPosition = -9.5f;

    [Header("Vertical Positions")]
    [SerializeField] private float titleYPosition = -20f;
    [SerializeField] private float labelsYPosition = -80f;
    [SerializeField] private float valuesYPosition = -110f;

    void Start()
    {
        // Appliquer la position X des vies si LifeDisplay est assigné
        if (lifeDisplay != null)
        {
            lifeDisplay.SetStartPositionX(livesXPosition);

            // Calculer la position Y en fonction de la HeaderBar
            if (headerBar != null)
            {
                float headerTop = headerBar.GetHeaderTop();
                float headerHeight = headerBar.GetHeaderHeight();
                // Positionner les vies au milieu de la barre d'entête
                float livesYPosition = headerTop - (headerHeight / 2f);
                lifeDisplay.SetStartPositionY(livesYPosition);
            }
        }

        SetupUI();
    }

    private void SetupUI()
    {
        // Créer le titre du jeu
        if (gameTitleText == null)
        {
            GameObject titleObj = new GameObject("GameTitle");
            titleObj.transform.parent = transform;

            gameTitleText = titleObj.AddComponent<TextMeshProUGUI>();
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();

            // Position au centre en haut
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(titleXPosition, titleYPosition);
            titleRect.sizeDelta = new Vector2(600, 80);

            gameTitleText.text = "SPACE LEADERS";
            gameTitleText.fontSize = 48;
            gameTitleText.fontStyle = FontStyles.Bold | FontStyles.Italic;
            gameTitleText.alignment = TextAlignmentOptions.Center;
            gameTitleText.color = new Color(0f, 1f, 1f); // Cyan pour style arcade spatial
            gameTitleText.characterSpacing = 5; // Espacement style arcade
            gameTitleText.enableWordWrapping = false; // Pas de retour à la ligne
            gameTitleText.overflowMode = TextOverflowModes.Overflow;

            // Effet outline pour style arcade
            gameTitleText.outlineWidth = 0.3f;
            gameTitleText.outlineColor = new Color(0f, 0.5f, 1f); // Contour bleu cyan

            // Appliquer la police personnalisée si disponible
            if (arcadeFont != null)
                gameTitleText.font = arcadeFont;
        }

        // Créer le label High Score (à gauche du titre)
        if (highScoreLabel == null)
        {
            GameObject highScoreLabelObj = new GameObject("HighScoreLabel");
            highScoreLabelObj.transform.parent = transform;

            highScoreLabel = highScoreLabelObj.AddComponent<TextMeshProUGUI>();
            RectTransform hsLabelRect = highScoreLabelObj.GetComponent<RectTransform>();

            // Position à gauche du titre (centré)
            hsLabelRect.anchorMin = new Vector2(0.5f, 1f);
            hsLabelRect.anchorMax = new Vector2(0.5f, 1f);
            hsLabelRect.pivot = new Vector2(0.5f, 1f);
            hsLabelRect.anchoredPosition = new Vector2(highScoreXPosition, labelsYPosition);
            hsLabelRect.sizeDelta = new Vector2(180, 40);

            highScoreLabel.text = "HIGH SCORE:";
            highScoreLabel.fontSize = 20;
            highScoreLabel.alignment = TextAlignmentOptions.Center;
            highScoreLabel.color = new Color(1f, 0.85f, 0f); // Couleur dorée
            highScoreLabel.fontStyle = FontStyles.Bold;
            highScoreLabel.characterSpacing = 2;

            if (arcadeFont != null)
                highScoreLabel.font = arcadeFont;
        }

        // Créer le label Score (à droite du titre)
        if (scoreLabel == null)
        {
            GameObject scoreLabelObj = new GameObject("ScoreLabel");
            scoreLabelObj.transform.parent = transform;

            scoreLabel = scoreLabelObj.AddComponent<TextMeshProUGUI>();
            RectTransform sLabelRect = scoreLabelObj.GetComponent<RectTransform>();

            // Position à droite du titre (centré)
            sLabelRect.anchorMin = new Vector2(0.5f, 1f);
            sLabelRect.anchorMax = new Vector2(0.5f, 1f);
            sLabelRect.pivot = new Vector2(0.5f, 1f);
            sLabelRect.anchoredPosition = new Vector2(scoreXPosition, labelsYPosition);
            sLabelRect.sizeDelta = new Vector2(180, 40);

            scoreLabel.text = "SCORE:";
            scoreLabel.fontSize = 20;
            scoreLabel.alignment = TextAlignmentOptions.Center;
            scoreLabel.color = Color.white;
            scoreLabel.fontStyle = FontStyles.Bold;
            scoreLabel.characterSpacing = 2;

            if (arcadeFont != null)
                scoreLabel.font = arcadeFont;
        }

        // Connecter au ScoreManager
        if (ScoreManager.Instance != null)
        {
            // Créer les objets pour afficher les valeurs numériques sous les labels
            CreateScoreValueDisplay();
            CreateHighScoreValueDisplay();
        }
    }

    private void CreateScoreValueDisplay()
    {
        GameObject scoreValueObj = new GameObject("ScoreValue");
        scoreValueObj.transform.parent = transform;

        TextMeshProUGUI scoreValueText = scoreValueObj.AddComponent<TextMeshProUGUI>();
        RectTransform scoreValueRect = scoreValueObj.GetComponent<RectTransform>();

        scoreValueRect.anchorMin = new Vector2(0.5f, 1f);
        scoreValueRect.anchorMax = new Vector2(0.5f, 1f);
        scoreValueRect.pivot = new Vector2(0.5f, 1f);
        scoreValueRect.anchoredPosition = new Vector2(scoreXPosition, valuesYPosition);
        scoreValueRect.sizeDelta = new Vector2(180, 50);

        scoreValueText.fontSize = 32;
        scoreValueText.fontStyle = FontStyles.Bold;
        scoreValueText.alignment = TextAlignmentOptions.Center;
        scoreValueText.color = Color.white;
        scoreValueText.characterSpacing = 3;

        if (arcadeFont != null)
            scoreValueText.font = arcadeFont;

        // Assigner au ScoreManager
        ScoreManager.Instance.scoreText = scoreValueText;
    }

    private void CreateHighScoreValueDisplay()
    {
        GameObject highScoreValueObj = new GameObject("HighScoreValue");
        highScoreValueObj.transform.parent = transform;

        TextMeshProUGUI highScoreValueText = highScoreValueObj.AddComponent<TextMeshProUGUI>();
        RectTransform highScoreValueRect = highScoreValueObj.GetComponent<RectTransform>();

        highScoreValueRect.anchorMin = new Vector2(0.5f, 1f);
        highScoreValueRect.anchorMax = new Vector2(0.5f, 1f);
        highScoreValueRect.pivot = new Vector2(0.5f, 1f);
        highScoreValueRect.anchoredPosition = new Vector2(highScoreXPosition, valuesYPosition);
        highScoreValueRect.sizeDelta = new Vector2(180, 50);

        highScoreValueText.fontSize = 32;
        highScoreValueText.fontStyle = FontStyles.Bold;
        highScoreValueText.alignment = TextAlignmentOptions.Center;
        highScoreValueText.color = new Color(1f, 0.85f, 0f); // Couleur dorée
        highScoreValueText.characterSpacing = 3;

        if (arcadeFont != null)
            highScoreValueText.font = arcadeFont;

        // Assigner au ScoreManager
        ScoreManager.Instance.highScoreText = highScoreValueText;
    }
}
