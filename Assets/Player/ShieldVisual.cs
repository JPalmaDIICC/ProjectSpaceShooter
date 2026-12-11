
using UnityEngine;

public class ShieldVisual : MonoBehaviour
{
    [Header("Shield Settings")]
    [SerializeField] private float radius = 0.8f;
    [SerializeField] private int segments = 64;
    [SerializeField] private float lineWidth = 0.045f;

    [SerializeField] private Color shieldColor =
        new Color(0.2f, 0.8f, 1f, 0.9f);

    private PlayerHealth playerHealth;
    private LineRenderer shieldLine;

    private void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();

        GameObject shieldObject =
            new GameObject("ShieldRing");

        shieldObject.transform.SetParent(
            transform, false);

        shieldLine =
            shieldObject.AddComponent<LineRenderer>();

        shieldLine.useWorldSpace = false;
        shieldLine.loop = true;

        shieldLine.positionCount = segments;

        shieldLine.startWidth = lineWidth;
        shieldLine.endWidth = lineWidth;

        shieldLine.sortingOrder = 20;

        shieldLine.material = new Material(
            Shader.Find("Sprites/Default"));

        shieldLine.startColor = shieldColor;
        shieldLine.endColor = shieldColor;

        CreateCircle();

        shieldLine.enabled = false;
    }

    private void CreateCircle()
    {
        for (int i = 0; i < segments; i++)
        {
            float angle =
                i * Mathf.PI * 2f / segments;

            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            shieldLine.SetPosition(
                i, new Vector3(x, y, 0f));
        }
    }

    private void Update()
    {
        if (playerHealth == null ||
            shieldLine == null)
            return;

        shieldLine.enabled =
            playerHealth.ShieldActive;

        if (playerHealth.ShieldActive)
        {
            float pulse = 1f +
                Mathf.Sin(Time.time * 6f) * 0.05f;

            shieldLine.transform.localScale =
                new Vector3(pulse, pulse, 1f);
        }
    }
}
