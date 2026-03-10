using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance { get; private set; }
    private static bool shouldAutoStartOnLoad = false;

    [Header("References")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI button1Text;
    [SerializeField] private TextMeshProUGUI button2Text;
    [SerializeField] private TMP_FontAsset arcadeFont;

    [Header("Arcade Colors")]
    [SerializeField] private Color bgDarkColor = new Color(0.01f, 0.02f, 0.08f, 0.9f);
    [SerializeField] private Color bgGlowColor = new Color(0.05f, 0.2f, 0.35f, 0.35f);
    [SerializeField] private Color scanlineColor = new Color(0f, 0.8f, 1f, 0.06f);
    [SerializeField] private Color titleColor = new Color(0f, 0.98f, 1f);
    [SerializeField] private Color buttonNormalColor = new Color(0.65f, 0.9f, 1f);
    [SerializeField] private Color buttonSelectedColor = new Color(1f, 0.95f, 0.3f);

    [Header("Arcade Motion")]
    [SerializeField][Range(0.5f, 6f)] private float selectedPulseSpeed = 2.5f;
    [SerializeField][Range(0f, 0.5f)] private float selectedPulseAmplitude = 0.25f;

    private enum MenuState { StartMenu, PauseMenu, GameOverMenu, Hidden }
    private MenuState currentState = MenuState.StartMenu;
    private int selectedButton = 0;
    private Image backgroundImage;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        CreateMenu();

        if (shouldAutoStartOnLoad)
        {
            shouldAutoStartOnLoad = false;
            StartCoroutine(AutoStartAfterSceneInit());
        }
        else
        {
            ShowStartMenu();
        }
    }

    private IEnumerator AutoStartAfterSceneInit()
    {
        // Laisser les autres Start() terminer (GameManager/PlayerController)
        yield return null;
        StartGame();
    }

    void Update()
    {
        if (currentState == MenuState.Hidden)
        {
            // Vérifier la pause pendant le jeu
            // Plusieurs boutons possibles pour la pause :
            // - P au clavier
            // - Escape au clavier  
            // - Start/Select du pad (boutons 6, 7, 8, 9 selon la manette)
            bool pausePressed = Input.GetKeyDown(KeyCode.P) ||
                                Input.GetKeyDown(KeyCode.Escape) ||
                                Input.GetKeyDown(KeyCode.JoystickButton6) ||  // Select sur certaines manettes
                                Input.GetKeyDown(KeyCode.JoystickButton7) ||  // Start sur certaines manettes
                                Input.GetKeyDown(KeyCode.JoystickButton8) ||  // Back sur Xbox
                                Input.GetKeyDown(KeyCode.JoystickButton9);    // Options sur PS

            if (pausePressed)
            {
                ShowPauseMenu();
            }
            return;
        }

        AnimateSelectedButton();

        // Navigation au clavier/pad
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetAxis("Vertical") > 0.5f)
        {
            selectedButton = 0;
            UpdateButtonColors();
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S) || Input.GetAxis("Vertical") < -0.5f)
        {
            selectedButton = 1;
            UpdateButtonColors();
        }

        // Validation
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetButtonDown("Fire1"))
        {
            OnButtonSelected();
        }
    }

    private void CreateMenu()
    {
        if (menuPanel != null) return;

        // Créer le panel principal
        menuPanel = new GameObject("MenuPanel");
        menuPanel.transform.parent = transform;
        Canvas canvas = menuPanel.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        menuPanel.AddComponent<CanvasScaler>();
        menuPanel.AddComponent<GraphicRaycaster>();

        // Fond principal fonce
        GameObject bg = new GameObject("Background");
        bg.transform.parent = menuPanel.transform;
        backgroundImage = bg.AddComponent<Image>();
        backgroundImage.color = bgDarkColor;
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Couche glow centrale pour effet borne d'arcade
        GameObject glow = new GameObject("Glow");
        glow.transform.parent = menuPanel.transform;
        Image glowImage = glow.AddComponent<Image>();
        glowImage.color = bgGlowColor;
        RectTransform glowRect = glow.GetComponent<RectTransform>();
        glowRect.anchorMin = new Vector2(0.2f, 0.2f);
        glowRect.anchorMax = new Vector2(0.8f, 0.8f);
        glowRect.sizeDelta = Vector2.zero;

        CreateScanlines();

        // Titre
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.parent = menuPanel.transform;
        titleText = titleObj.AddComponent<TextMeshProUGUI>();
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0, 165);
        titleRect.sizeDelta = new Vector2(800, 120);

        titleText.fontSize = 78;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = titleColor;
        titleText.characterSpacing = 10;
        titleText.enableVertexGradient = true;
        titleText.colorGradient = new VertexGradient(
            new Color(0.9f, 1f, 1f),
            new Color(0.9f, 1f, 1f),
            new Color(0f, 0.95f, 1f),
            new Color(0f, 0.95f, 1f)
        );
        titleText.outlineWidth = 0.28f;
        titleText.outlineColor = new Color(0f, 0.45f, 0.8f);
        if (arcadeFont != null) titleText.font = arcadeFont;

        // Bouton 1
        GameObject btn1Obj = new GameObject("Button1");
        btn1Obj.transform.parent = menuPanel.transform;
        button1Text = btn1Obj.AddComponent<TextMeshProUGUI>();
        RectTransform btn1Rect = btn1Obj.GetComponent<RectTransform>();
        btn1Rect.anchorMin = new Vector2(0.5f, 0.5f);
        btn1Rect.anchorMax = new Vector2(0.5f, 0.5f);
        btn1Rect.pivot = new Vector2(0.5f, 0.5f);
        btn1Rect.anchoredPosition = new Vector2(0, -12);
        btn1Rect.sizeDelta = new Vector2(400, 60);

        button1Text.fontSize = 40;
        button1Text.fontStyle = FontStyles.Bold;
        button1Text.alignment = TextAlignmentOptions.Center;
        button1Text.characterSpacing = 6;
        button1Text.outlineWidth = 0.2f;
        button1Text.outlineColor = new Color(0f, 0.1f, 0.25f);
        if (arcadeFont != null) button1Text.font = arcadeFont;

        // Bouton 2
        GameObject btn2Obj = new GameObject("Button2");
        btn2Obj.transform.parent = menuPanel.transform;
        button2Text = btn2Obj.AddComponent<TextMeshProUGUI>();
        RectTransform btn2Rect = btn2Obj.GetComponent<RectTransform>();
        btn2Rect.anchorMin = new Vector2(0.5f, 0.5f);
        btn2Rect.anchorMax = new Vector2(0.5f, 0.5f);
        btn2Rect.pivot = new Vector2(0.5f, 0.5f);
        btn2Rect.anchoredPosition = new Vector2(0, -92);
        btn2Rect.sizeDelta = new Vector2(400, 60);

        button2Text.fontSize = 40;
        button2Text.fontStyle = FontStyles.Bold;
        button2Text.alignment = TextAlignmentOptions.Center;
        button2Text.characterSpacing = 6;
        button2Text.outlineWidth = 0.2f;
        button2Text.outlineColor = new Color(0f, 0.1f, 0.25f);
        if (arcadeFont != null) button2Text.font = arcadeFont;

        // Astuce d'usage en bas de l'ecran
        GameObject hintObj = new GameObject("Hint");
        hintObj.transform.parent = menuPanel.transform;
        TextMeshProUGUI hintText = hintObj.AddComponent<TextMeshProUGUI>();
        RectTransform hintRect = hintObj.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.5f, 0f);
        hintRect.anchorMax = new Vector2(0.5f, 0f);
        hintRect.pivot = new Vector2(0.5f, 0f);
        hintRect.anchoredPosition = new Vector2(0f, 26f);
        hintRect.sizeDelta = new Vector2(900f, 40f);
        hintText.text = "UP/DOWN TO CHOOSE   ENTER/FIRE TO CONFIRM";
        hintText.fontSize = 20;
        hintText.alignment = TextAlignmentOptions.Center;
        hintText.characterSpacing = 3;
        hintText.color = new Color(0.6f, 0.9f, 1f, 0.8f);
        if (arcadeFont != null) hintText.font = arcadeFont;
    }

    private void CreateScanlines()
    {
        for (int i = 0; i < 22; i++)
        {
            GameObject line = new GameObject($"Scanline_{i}");
            line.transform.parent = menuPanel.transform;
            Image lineImage = line.AddComponent<Image>();
            lineImage.color = scanlineColor;

            RectTransform lineRect = line.GetComponent<RectTransform>();
            float y = (i + 0.5f) / 22f;
            lineRect.anchorMin = new Vector2(0f, y);
            lineRect.anchorMax = new Vector2(1f, y);
            lineRect.pivot = new Vector2(0.5f, 0.5f);
            lineRect.sizeDelta = new Vector2(0f, 2f);
        }
    }

    public void ShowStartMenu()
    {
        currentState = MenuState.StartMenu;
        titleText.text = "SPACE LEADERS";
        button1Text.text = "> START <";
        button2Text.text = "QUIT";
        selectedButton = 0;
        UpdateButtonColors();
        menuPanel.SetActive(true);
        Time.timeScale = 0f;
        if (backgroundImage != null) backgroundImage.color = bgDarkColor;
    }

    public void ShowPauseMenu()
    {
        currentState = MenuState.PauseMenu;
        titleText.text = "PAUSED";
        button1Text.text = "> RESUME <";
        button2Text.text = "QUIT";
        selectedButton = 0;
        UpdateButtonColors();
        menuPanel.SetActive(true);
        Time.timeScale = 0f;
        if (backgroundImage != null) backgroundImage.color = new Color(0.03f, 0.03f, 0.09f, 0.9f);

        // Arrêter la musique
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PauseMusic();
        }
    }

    public void ShowGameOverMenu()
    {
        currentState = MenuState.GameOverMenu;
        titleText.text = "GAME OVER";
        button1Text.text = "> RESTART <";
        button2Text.text = "QUIT";
        selectedButton = 0;
        UpdateButtonColors();
        menuPanel.SetActive(true);
        Time.timeScale = 0f;
        if (backgroundImage != null) backgroundImage.color = new Color(0.12f, 0.01f, 0.04f, 0.9f);
    }

    public void HideMenu()
    {
        currentState = MenuState.Hidden;
        menuPanel.SetActive(false);
        Time.timeScale = 1f;

        // Reprendre la musique si c'était une pause
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResumeMusic();
        }
    }

    private void UpdateButtonColors()
    {
        button1Text.color = selectedButton == 0 ? buttonSelectedColor : buttonNormalColor;
        button2Text.color = selectedButton == 1 ? buttonSelectedColor : buttonNormalColor;

        // Ajouter/retirer les flèches
        if (selectedButton == 0)
        {
            button1Text.text = button1Text.text.Replace("> ", "").Replace(" <", "");
            button1Text.text = "> " + button1Text.text + " <";
            button2Text.text = button2Text.text.Replace("> ", "").Replace(" <", "");
        }
        else
        {
            button2Text.text = button2Text.text.Replace("> ", "").Replace(" <", "");
            button2Text.text = "> " + button2Text.text + " <";
            button1Text.text = button1Text.text.Replace("> ", "").Replace(" <", "");
        }
    }

    private void AnimateSelectedButton()
    {
        float pulse = 1f + Mathf.PingPong(Time.unscaledTime * selectedPulseSpeed, selectedPulseAmplitude);
        button1Text.transform.localScale = selectedButton == 0 ? new Vector3(pulse, pulse, 1f) : Vector3.one;
        button2Text.transform.localScale = selectedButton == 1 ? new Vector3(pulse, pulse, 1f) : Vector3.one;
    }

    private void OnButtonSelected()
    {
        if (selectedButton == 0)
        {
            // Bouton 1
            switch (currentState)
            {
                case MenuState.StartMenu:
                    StartGame();
                    break;
                case MenuState.PauseMenu:
                    ResumeGame();
                    break;
                case MenuState.GameOverMenu:
                    RestartGame();
                    break;
            }
        }
        else
        {
            // Bouton 2 - Quit
            QuitGame();
        }
    }

    private void StartGame()
    {
        HideMenu();

        // Activer le player
        PlayerController player = FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
        if (player != null)
        {
            player.gameObject.SetActive(true);
        }

        // Notifier le GameManager que le jeu démarre
        GameManager gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null)
        {
            gameManager.StartGame();
        }
    }

    private void ResumeGame()
    {
        HideMenu();
    }

    private void RestartGame()
    {
        shouldAutoStartOnLoad = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartFromGameOver()
    {
        RestartGame();
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
