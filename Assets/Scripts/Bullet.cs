using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float screenRightBound = 10f; // Ajustez cette valeur en fonction de la limite droite de votre écran

    void Update()
    {
        // Déplacement horizontal de la balle vers la droite
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        // Détruire la balle si elle sort de l'écran par la droite
        if (transform.position.x > screenRightBound)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Si la balle touche un objet tagué "Enemy"
        if (other.CompareTag("Enemy"))
        {
            // Tenter d'obtenir le composant Enemy de l'objet touché
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(1); // L'ennemi subit 1 point de dégât
            }
            Destroy(gameObject); // Détruire la balle après avoir touché l'ennemi
        }
    }
}
