using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    public int health = 1;
    public float screenLeftBound = -10f;

    private GameManager gameManager; // Déclaration de la référence au GameManager

    void Start()
    {
        // Trouver le GameManager au démarrage
        gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogError("GameManager not found in the scene!");
        }
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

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
