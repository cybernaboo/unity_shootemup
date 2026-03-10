using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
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

    [Header("Menu Colors")]
    [SerializeField] private Color titleColor = new Color(0f, 1f, 1f); // Cyan
    [SerializeField] private Color buttonNormalColor = Color.white;
    [SerializeField] private Color buttonSelectedColor = new Color(1f, 1f, 0f); // Jaune

    private enum MenuState { StartMenu, PauseMenu, GameOverMenu, Hidden }
    private MenuState currentState = MenuState.StartMenu;
    private int selectedButton = 0;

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
            // Verifier la pause pendant le jeu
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

        // Creer le panel principal
        menuPanel = new GameObject("MenuPanel");
        menuPanel.transform.parent = transform;
        Canvas canvas = menuPanel.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        menuPanel.AddComponent<UnityEngine.UI.CanvasScaler>();
        menuPanel.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        // Fond semi-transparent
        GameObject bg = new GameObject("Background");
        bg.transform.parent = menuPanel.transform;
        UnityEngine.UI.Image bgImage = bg.AddComponent<UnityEngine.UI.Image>();
        bgImage.color = new Color(0f, 0f, 0f, 0.8f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Titre
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.parent = menuPanel.transform;
        titleText = titleObj.AddComponent<TextMeshProUGUI>();
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0, 150);
        titleRect.sizeDelta = new Vector2(800, 120);

        titleText.fontSize = 72;
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.color = titleColor;
        titleText.characterSpacing = 8;
        titleText.outlineWidth = 0.4f;
        titleText.outlineColor = new Color(0f, 0.5f, 1f);
        if (arcadeFont != null) titleText.font = arcadeFont;

        // Bouton 1
        GameObject btn1Obj = new GameObject("Button1");
        btn1Obj.transform.parent = menuPanel.transform;
        button1Text = btn1Obj.AddComponent<TextMeshProUGUI>();
        RectTransform btn1Rect = btn1Obj.GetComponent<RectTransform>();
        btn1Rect.anchorMin = new Vector2(0.5f, 0.5f);
        btn1Rect.anchorMax = new Vector2(0.5f, 0.5f);
        btn1Rect.pivot = new Vector2(0.5f, 0.5f);
        btn1Rect.anchoredPosition = new Vector2(0, -20);
        btn1Rect.sizeDelta = new Vector2(400, 60);

        button1Text.fontSize = 36;
        button1Text.fontStyle = FontStyles.Bold;
        button1Text.alignment = TextAlignmentOptions.Center;
        button1Text.characterSpacing = 4;
        if (arcadeFont != null) button1Text.font = arcadeFont;

        // Bouton 2
        GameObject btn2Obj = new GameObject("Button2");
        btn2Obj.transform.parent = menuPanel.transform;
        button2Text = btn2Obj.AddComponent<TextMeshProUGUI>();
        RectTransform btn2Rect = btn2Obj.GetComponent<RectTransform>();
        btn2Rect.anchorMin = new Vector2(0.5f, 0.5f);
        btn2Rect.anchorMax = new Vector2(0.5f, 0.5f);
        btn2Rect.pivot = new Vector2(0.5f, 0.5f);
        btn2Rect.anchoredPosition = new Vector2(0, -100);
        btn2Rect.sizeDelta = new Vector2(400, 60);

        button2Text.fontSize = 36;
        button2Text.fontStyle = FontStyles.Bold;
        button2Text.alignment = TextAlignmentOptions.Center;
        button2Text.characterSpacing = 4;
        if (arcadeFont != null) button2Text.font = arcadeFont;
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

        // Arreter la musique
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
    }

    public void HideMenu()
    {
        currentState = MenuState.Hidden;
        menuPanel.SetActive(false);
        Time.timeScale = 1f;

        // Reprendre la musique si c'etait une pause
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResumeMusic();
        }
    }

    private void UpdateButtonColors()
    {
        button1Text.color = selectedButton == 0 ? buttonSelectedColor : buttonNormalColor;
        button2Text.color = selectedButton == 1 ? buttonSelectedColor : buttonNormalColor;

        // Ajouter/retirer les fleches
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

        // Notifier le GameManager que le jeu demarre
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
