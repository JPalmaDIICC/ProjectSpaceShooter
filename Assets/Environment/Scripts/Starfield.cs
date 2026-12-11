
using UnityEngine;

public class Starfield : MonoBehaviour
{
    [Header("Star Settings")]
    [SerializeField] private int starCount = 100;
    [SerializeField] private float minSpeed = 0.3f;
    [SerializeField] private float maxSpeed = 2f;

    [Header("Star Size")]
    [SerializeField] private float minSize = 0.02f;
    [SerializeField] private float maxSize = 0.07f;

    private Transform[] stars;
    private float[] speeds;

    private Camera mainCamera;
    private Sprite starSprite;

    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    private void Start()
    {
        mainCamera = Camera.main;

        if (mainCamera == null)
            return;

        CalculateBounds();
        CreateStarSprite();
        CreateStars();
    }

    private void CalculateBounds()
    {
        float height = mainCamera.orthographicSize;
        float width = height * mainCamera.aspect;

        Vector3 center = mainCamera.transform.position;

        minX = center.x - width;
        maxX = center.x + width;

        minY = center.y - height;
        maxY = center.y + height;
    }

    private void CreateStarSprite()
    {
        Texture2D texture = new Texture2D(8, 8);

        texture.filterMode = FilterMode.Point;

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                texture.SetPixel(x, y, Color.white);
            }
        }

        texture.Apply();

        starSprite = Sprite.Create(
            texture,
            new Rect(0, 0, 8, 8),
            new Vector2(0.5f, 0.5f),
            8f
        );
    }

    private void CreateStars()
    {
        stars = new Transform[starCount];
        speeds = new float[starCount];

        for (int i = 0; i < starCount; i++)
        {
            GameObject star =
                new GameObject("Star_" + i);

            star.transform.SetParent(transform);

            SpriteRenderer renderer =
                star.AddComponent<SpriteRenderer>();

            renderer.sprite = starSprite;
            renderer.sortingOrder = -10;

            float brightness =
                Random.Range(0.3f, 1f);

            renderer.color = new Color(
                brightness * 0.8f,
                brightness * 0.9f,
                brightness,
                1f
            );

            float size =
                Random.Range(minSize, maxSize);

            star.transform.localScale =
                new Vector3(size, size, 1f);

            star.transform.position = new Vector3(
                Random.Range(minX, maxX),
                Random.Range(minY, maxY),
                0f
            );

            stars[i] = star.transform;

            speeds[i] = Random.Range(
                minSpeed, maxSpeed);
        }
    }

    private void Update()
    {
        if (stars == null)
            return;

        CalculateBounds();

        for (int i = 0; i < stars.Length; i++)
        {
            Vector3 position = stars[i].position;

            position.y -=
                speeds[i] * Time.deltaTime;

            if (position.y < minY)
            {
                position.y = maxY;

                position.x =
                    Random.Range(minX, maxX);
            }

            stars[i].position = position;
        }
    }
}

