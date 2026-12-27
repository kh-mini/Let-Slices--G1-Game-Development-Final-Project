using UnityEngine;

public class DestroyWhenOffScreen : MonoBehaviour
{
    public float margin = 2f;          // how far below the screen counts as gone
    public float maxLifetime = 15f;    // safety net

    private Rigidbody[] pieces;
    private float limitY;

    private void Start()
    {
        pieces = GetComponentsInChildren<Rigidbody>();

        Camera cam = Camera.main;
        float dist = Mathf.Abs(cam.transform.position.z);
        limitY = cam.ViewportToWorldPoint(new Vector3(0.5f, 0f, dist)).y - margin;

        Destroy(gameObject, maxLifetime);
    }

    private void Update()
    {
        // Keep it alive while any piece is still above the bottom of the screen
        foreach (Rigidbody piece in pieces)
        {
            if (piece != null && piece.transform.position.y > limitY)
                return;
        }

        Destroy(gameObject);
    }
}