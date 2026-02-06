using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Health System")]
    public int maxLives = 3;
    private int currentLives;
    private bool isInvulnerable = false;
    private float invulnerabilityTime = 1.5f;
    private SpriteRenderer spriteRenderer;

    [Header("Movement Bounds")]
    [SerializeField] private HeaderBar headerBar; // Référence à la barre d'entête
    [SerializeField] private float bottomBoundOffset = 0.5f; // Marge du bas
    [SerializeField] private float leftBoundOffset = 0.5f; // Marge gauche
    [SerializeField] private float rightBoundOffset = 0.5f; // Marge droite

    private float minX, maxX, minY, maxY;
    private float spriteHalfWidth, spriteHalfHeight;

    void Start()
    {
        currentLives = maxLives;
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Calculer la taille du sprite pour les limites
        CalculateSpriteBounds();
        CalculateScreenBounds();

        // Notifier le LifeDisplay
        LifeDisplay lifeDisplay = FindFirstObjectByType<LifeDisplay>();
        if (lifeDisplay != null)
        {
            lifeDisplay.Initialize(this);
        }

        // Désactiver le player au démarrage (il sera activé quand le jeu commence)
        if (MenuManager.Instance != null)
        {
            gameObject.SetActive(false);
        }
    }

    void OnEnable()
    {
        // Recalculer les bounds quand le player est activé
        if (spriteRenderer != null)
        {
            CalculateSpriteBounds();
            CalculateScreenBounds();
        }
    }

    private void CalculateSpriteBounds()
    {
        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            // Calculer la moitié de la taille réelle du sprite à l'écran
            spriteHalfWidth = spriteRenderer.bounds.extents.x;
            spriteHalfHeight = spriteRenderer.bounds.extents.y;
        }
        else
        {
            // Valeurs par défaut si pas de sprite
            spriteHalfWidth = 0.5f;
            spriteHalfHeight = 0.5f;
        }
    }

    private void CalculateScreenBounds()
    {
        // Calculer les limites de l'écran basées sur la caméra
        float cameraHeight = Camera.main.orthographicSize;
        float cameraWidth = cameraHeight * Camera.main.aspect;

        // Limites avec marges et taille du sprite
        minX = -cameraWidth + leftBoundOffset + spriteHalfWidth;
        maxX = cameraWidth - rightBoundOffset - spriteHalfWidth;
        minY = -cameraHeight + bottomBoundOffset + spriteHalfHeight;

        // Utiliser HeaderBar pour la limite haute si disponible
        if (headerBar != null)
        {
            maxY = headerBar.GetPlayAreaTop() - spriteHalfHeight;
            Debug.Log($"Player bounds: minY={minY:F2}, maxY={maxY:F2}, PlayAreaTop={headerBar.GetPlayAreaTop():F2}");
        }
        else
        {
            // Fallback si pas de HeaderBar
            maxY = cameraHeight - 0.5f - spriteHalfHeight;
            Debug.LogWarning("HeaderBar non assigné au PlayerController. Utilisation de valeur par défaut.");
        }
    }

    void Update()
    {
        // Player Movement
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horizontalInput, verticalInput, 0f) * moveSpeed * Time.deltaTime;
        transform.Translate(movement);

        // Contraindre le player dans les limites de l'écran
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, minY, maxY);
        transform.position = clampedPosition;

        // Shooting - Multiple input methods
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0) || Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && firePoint != null)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            // Jouer le son de tir
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayPlayerShoot();
            }
        }
        else
        {
            Debug.LogWarning("Bullet Prefab or Fire Point not assigned to PlayerController.");
        }
    }

    public void TakeDamage()
    {
        if (isInvulnerable) return;

        currentLives--;

        // Notifier le LifeDisplay
        LifeDisplay lifeDisplay = FindFirstObjectByType<LifeDisplay>();
        if (lifeDisplay != null)
        {
            lifeDisplay.UpdateLives(currentLives);
        }

        if (currentLives <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityCoroutine());
        }
    }

    private System.Collections.IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        // Effet de clignotement
        while (elapsed < invulnerabilityTime)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
            }
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }
        isInvulnerable = false;
    }

    private void Die()
    {
        // Désactiver les contrôles et rendre invisible immédiatement
        enabled = false;
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        // Jouer le son d'explosion via AudioManager qui persiste
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayPlayerExplosion();
        }

        // Appeler GameOver et détruire après un délai suffisant pour le son
        StartCoroutine(DeathCoroutine());
    }

    private System.Collections.IEnumerator DeathCoroutine()
    {
        // Attendre plus longtemps pour être sûr que le son se joue
        yield return new WaitForSecondsRealtime(0.5f);

        GameManager gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null)
        {
            gameManager.GameOver();
        }
        Destroy(gameObject);
    }

    public int GetCurrentLives()
    {
        return currentLives;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage();
        }
    }
}
