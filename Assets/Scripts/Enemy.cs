using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Movement Settings")]
    public float minSpeed = 2f;    // Vitesse lente
    public float maxSpeed = 6f;    // Vitesse rapide
    private float currentSpeed;     // La vitesse choisie pour cet astéroïde précis

    public float speed = 3f;
    public float rotationSpeed = 100f; // Vitesse de la rotation
    public int health = 1;
    public float screenLeftBound = -10f;

    private GameManager gameManager; // Déclaration de la référence au GameManager

    void Start()
    {
        // 1. Définir une vitesse aléatoire unique pour cet ennemi
        currentSpeed = Random.Range(minSpeed, maxSpeed);

        // 2. Calculer la limite de destruction (dynamique selon l'écran)
        float cameraHeight = Camera.main.orthographicSize;
        float cameraWidth = cameraHeight * Camera.main.aspect;
        screenLeftBound = -cameraWidth - 2f;

        // 3. Incline l'astéroïde de 45 degrés au départ
        //transform.rotation = Quaternion.Euler(0, 0, 45f);
        // Trouver le GameManager au démarrage
        gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogError("GameManager not found in the scene!");
        }
    }

    void Update()
    {
        // 1. Mouvement vers la gauche
        // Utiliser currentSpeed au lieu de la vitesse fixe
        transform.Translate(Vector3.left * currentSpeed * Time.deltaTime, Space.World);

        // 2. Rotation sur l'axe Z (sens anti-horaire pour donner l'impression de rouler)
        // 45 degrés * Time.deltaTime permet une rotation fluide
        float rotationSpeed = currentSpeed * 20f; // Plus il va vite, plus il tourne vite
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

        // 3. Destruction hors écran
        if (transform.position.x < screenLeftBound)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            // Jouer le son d'explosion
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayEnemyExplosion();
            }

            ScoreManager.Instance.AddScore(100);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Player")) // Si l'ennemi touche le joueur
        {
            // Le PlayerController gère les dégâts via son propre OnTriggerEnter2D
            // On détruit juste l'ennemi
            Destroy(gameObject);
        }
    }
}
