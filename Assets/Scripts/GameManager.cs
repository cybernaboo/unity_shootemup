using UnityEngine;
using TMPro; // N'oubliez pas d'ajouter ceci pour TextMeshPro
using UnityEngine.SceneManagement; // Pour recharger la scène
#if UNITY_EDITOR
using UnityEditor; // Pour quitter le mode Play dans l'éditeur
#endif

public class GameManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    //public float initialEnemySpawnInterval = 2f;
    public float minEnemySpawnInterval = 0.5f;
    public float spawnIntervalDecreaseRate = 0.05f;
    public float scrollSpeed = 1f;

    private float currentEnemySpawnInterval;
    private float nextEnemySpawnTime;

    public float spawnXPosition = 10f;
    public float minYPosition = -0.5f;
    public float maxYPosition = 4f;

    [Header("Enemy Spawn Bounds")]
    [SerializeField] private HeaderBar headerBar; // Référence à la barre d'entête
    [SerializeField] private float bottomBoundOffset = 0.5f;
    [SerializeField] private float initialEnemySpawnInterval = 2f;

    // --- NOUVELLES VARIABLES POUR LE GAME OVER ---
    public TextMeshProUGUI gameOverText; // Référence à votre UI TextMeshPro
    private bool isGameOver = false;
    private bool isGameStarted = false; // Le jeu a-t-il démarré ?

    void Start()
    {
        currentEnemySpawnInterval = initialEnemySpawnInterval;
        nextEnemySpawnTime = Time.time + currentEnemySpawnInterval;

        // Calculer les limites de spawn basées sur la caméra
        CalculateSpawnBounds();

        // Cacher le texte Game Over au démarrage
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        // Le jeu démarre en pause avec le menu
        Time.timeScale = 0f;
        isGameOver = false;
        isGameStarted = false;
    }

    private void CalculateSpawnBounds()
    {
        float cameraHeight = Camera.main.orthographicSize;

        // Appliquer les mêmes limites que le player en utilisant HeaderBar
        if (headerBar != null)
        {
            maxYPosition = headerBar.GetPlayAreaTop();
        }
        else
        {
            // Fallback si pas de HeaderBar
            maxYPosition = cameraHeight - 0.5f;
            Debug.LogWarning("HeaderBar non assigné au GameManager. Utilisation de valeur par défaut.");
        }

        minYPosition = -cameraHeight + bottomBoundOffset;
    }

    void Update()
    {
        // Quitter le jeu avec la touche Echap
        if (Input.GetKeyDown(KeyCode.Escape))
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // Si le jeu est terminé, vérifier la touche 'R' pour redémarrer
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
            return; // Ne pas exécuter le reste de la logique de jeu si c'est Game Over
        }

        // Ne pas spawner si le jeu n'a pas démarré
        if (!isGameStarted)
        {
            return;
        }

        // Logique de défilement du décor (inchangée)
        // ...

        // Gestion du spawn des ennemis (inchangée)
        if (Time.time >= nextEnemySpawnTime)
        {
            SpawnEnemy();
            currentEnemySpawnInterval = Mathf.Max(minEnemySpawnInterval, currentEnemySpawnInterval - spawnIntervalDecreaseRate * Time.deltaTime);
            nextEnemySpawnTime = Time.time + currentEnemySpawnInterval;
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab != null)
        {
            float randomY = Random.Range(minYPosition, maxYPosition);
            Instantiate(enemyPrefab, new Vector3(spawnXPosition, randomY, 0f), Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("Enemy Prefab not assigned to GameManager.");
        }
    }

    // --- NOUVELLE MÉTHODE POUR DÉCLENCHER LE GAME OVER ---
    public void GameOver()
    {
        isGameOver = true;

        // Utiliser le MenuManager au lieu du texte simple
        if (MenuManager.Instance != null)
        {
            MenuManager.Instance.ShowGameOverMenu();
        }
        else
        {
            // Fallback si pas de MenuManager
            Time.timeScale = 0f;
            if (gameOverText != null)
            {
                gameOverText.gameObject.SetActive(true);
            }
        }

        Debug.Log("Game Over!");
    }

    // --- MÉTHODE POUR DÉMARRER LE JEU ---
    public void StartGame()
    {
        isGameStarted = true;
        isGameOver = false;
        nextEnemySpawnTime = Time.time + currentEnemySpawnInterval;
    }

    // --- NOUVELLE MÉTHODE POUR REDÉMARRER LE JEU ---
    void RestartGame()
    {
        // Recharger la scène actuelle
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
