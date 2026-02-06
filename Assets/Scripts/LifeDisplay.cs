using UnityEngine;
using System.Collections.Generic;

public class LifeDisplay : MonoBehaviour
{
    [Header("Life Icon Settings")]
    [SerializeField] private Vector2 startPosition = new Vector2(-9.5f, 5.3f);
    [SerializeField] private float iconSpacing = 0.6f;
    [SerializeField] private float iconScale = 0.3f;
    [SerializeField] private float yOffsetFromHeader = -0.3f; // Offset sous la barre d'entête

    private PlayerController player;
    private List<GameObject> lifeIcons = new List<GameObject>();

    public void SetStartPositionX(float xPosition)
    {
        startPosition.x = xPosition;
        // Recréer les icônes si elles existent déjà
        if (lifeIcons.Count > 0 && player != null)
        {
            CreateLifeIcons();
        }
    }

    public void SetStartPositionY(float yPosition)
    {
        startPosition.y = yPosition;
        // Recréer les icônes si elles existent déjà
        if (lifeIcons.Count > 0 && player != null)
        {
            CreateLifeIcons();
        }
    }

    public void Initialize(PlayerController playerController)
    {
        player = playerController;
        CreateLifeIcons();
    }

    private void CreateLifeIcons()
    {
        // Nettoyer les icônes existantes
        foreach (GameObject icon in lifeIcons)
        {
            if (icon != null)
                Destroy(icon);
        }
        lifeIcons.Clear();

        if (player == null) return;

        // Récupérer le sprite du joueur
        SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
        if (playerSprite == null || playerSprite.sprite == null)
        {
            Debug.LogWarning("Player n'a pas de SpriteRenderer ou de sprite!");
            return;
        }

        // Créer les icônes de vie
        for (int i = 0; i < player.maxLives; i++)
        {
            GameObject lifeIcon = new GameObject($"LifeIcon_{i}");
            lifeIcon.transform.parent = transform;

            SpriteRenderer sr = lifeIcon.AddComponent<SpriteRenderer>();
            sr.sprite = playerSprite.sprite;
            sr.sortingOrder = 100; // Au-dessus de tout

            // Position en haut à gauche
            Vector3 iconPosition = new Vector3(
                startPosition.x + (i * iconSpacing),
                startPosition.y,
                0
            );
            lifeIcon.transform.position = iconPosition;

            // Taille réduite (divisée par 3)
            lifeIcon.transform.localScale = player.transform.localScale * iconScale;

            lifeIcons.Add(lifeIcon);
        }
    }

    public void UpdateLives(int currentLives)
    {
        // Désactiver les icônes en trop
        for (int i = 0; i < lifeIcons.Count; i++)
        {
            if (lifeIcons[i] != null)
            {
                lifeIcons[i].SetActive(i < currentLives);
            }
        }
    }

    void OnDestroy()
    {
        foreach (GameObject icon in lifeIcons)
        {
            if (icon != null)
                Destroy(icon);
        }
        lifeIcons.Clear();
    }
}
