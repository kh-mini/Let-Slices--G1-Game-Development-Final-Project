using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class FloatingText : MonoBehaviour
{
    public float lifetime = 1f;
    public float riseSpeed = 3f;

    private TMP_Text label;
    private Color baseColor;
    private float timer;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
        baseColor = label.color;
    }

    public void Setup(string message, Color color)
    {
        label.text = message;
        baseColor = color;
        label.color = color;
    }

    private void Update()
    {
        // Unscaled time, so it still animates if the game freezes on Game Over
        float dt = Time.unscaledDeltaTime;
        timer += dt;

        transform.position += Vector3.up * riseSpeed * dt;

        Color c = baseColor;
        c.a = 1f - timer / lifetime;      // fade out
        label.color = c;

        if (timer >= lifetime)
            Destroy(gameObject);
    }
}