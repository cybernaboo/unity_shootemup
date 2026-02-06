using UnityEngine;
using System.Collections.Generic;

public class BackgroundManager : MonoBehaviour
{
    private class Star
    {
        public GameObject gameObject;
        public float speed;
        public float rightBound;
        public float leftBound;
        public float topBound;
        public float bottomBound;
    }

    [Header("Star Settings")]
    [SerializeField] private int numberOfStars = 150;
    [SerializeField] private float minSpeed = 1f;
    [SerializeField] private float maxSpeed = 3f;
    [SerializeField] private float minSize = 0.05f;
    [SerializeField] private float maxSize = 0.15f;

    private List<Star> stars = new List<Star>();
    private Sprite starSprite;

    void Start()
    {
        CreateStarSprite();
        InitializeStars();
    }

    private void CreateStarSprite()
    {
        // Créer une texture 4x4 pour un petit carré blanc
        Texture2D texture = new Texture2D(4, 4);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.white;
        texture.SetPixels(pixels);
        texture.Apply();

        starSprite = Sprite.Create(texture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
    }

    private void InitializeStars()
    {
        // Calculer les limites de la caméra
        float height = Camera.main.orthographicSize;
        float width = height * Camera.main.aspect;

        for (int i = 0; i < numberOfStars; i++)
        {
            GameObject starObj = new GameObject($"Star_{i}");
            starObj.transform.parent = transform;

            SpriteRenderer sr = starObj.AddComponent<SpriteRenderer>();
            sr.sprite = starSprite;
            sr.sortingOrder = -100; // Derrière tout

            // Taille et luminosité aléatoires
            float size = Random.Range(minSize, maxSize);
            starObj.transform.localScale = Vector3.one * size;
            sr.color = new Color(1f, 1f, 1f, Random.Range(0.3f, 1f));

            // Position aléatoire
            starObj.transform.position = new Vector3(
                Random.Range(-width, width),
                Random.Range(-height, height),
                0
            );

            Star star = new Star
            {
                gameObject = starObj,
                speed = Random.Range(minSpeed, maxSpeed),
                rightBound = width,
                leftBound = -width,
                topBound = height,
                bottomBound = -height
            };

            stars.Add(star);
        }
    }

    void Update()
    {
        foreach (Star star in stars)
        {
            // Déplacer vers la gauche
            star.gameObject.transform.Translate(Vector3.left * star.speed * Time.deltaTime);

            // Réapparaître à droite si sorti à gauche
            if (star.gameObject.transform.position.x < star.leftBound)
            {
                Vector3 pos = star.gameObject.transform.position;
                pos.x = star.rightBound;
                pos.y = Random.Range(star.bottomBound, star.topBound);
                star.gameObject.transform.position = pos;

                // Nouvelle luminosité
                SpriteRenderer sr = star.gameObject.GetComponent<SpriteRenderer>();
                sr.color = new Color(1f, 1f, 1f, Random.Range(0.3f, 1f));
            }
        }
    }

    void OnDestroy()
    {
        foreach (Star star in stars)
        {
            if (star.gameObject != null)
                Destroy(star.gameObject);
        }
        stars.Clear();
    }
}
