using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Header("Snack Settings")]
    public GameObject whole;
    public GameObject sliced;      // must be a PREFAB from the Project window
    public int points = 10;

    [Header("Effects")]
    public ParticleSystem juiceEffect;

    [Header("Missed snack")]
    public float missOffset = 1f;  // how far below the screen counts as missed

    private Rigidbody fruitRigidbody;
    private bool isSliced;

    private float screenBottomY;
    private float missLineY;
    private bool hasBeenOnScreen;

    private void Awake()
    {
        fruitRigidbody = GetComponent<Rigidbody>();

        if (juiceEffect == null)
            juiceEffect = GetComponentInChildren<ParticleSystem>(true);

        // Work out where the bottom of the screen is
        Camera cam = Camera.main;

        if (cam != null)
        {
            float dist = Mathf.Abs(cam.transform.position.z);
            screenBottomY = cam.ViewportToWorldPoint(new Vector3(0.5f, 0f, dist)).y;
            missLineY = screenBottomY - missOffset;
        }
        else
        {
            screenBottomY = -10f;
            missLineY = -11f;
        }
    }

    private void Update()
    {
        if (isSliced) return;

        // It must rise into the screen first, so a weak throw isn't counted unfairly
        if (transform.position.y > screenBottomY)
            hasBeenOnScreen = true;

        // Falling below the screen without being sliced = a miss
        if (hasBeenOnScreen
            && transform.position.y < missLineY
            && fruitRigidbody.linearVelocity.y < 0f)
        {
            if (GameManager.Instance != null)
                GameManager.Instance.MissSnack();

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isSliced || !other.CompareTag("Player"))
            return;

        Blade blade = other.GetComponent<Blade>();

        if (blade != null && blade.slicing)
        {
            Slice(blade.direction, blade.sliceForce);
        }
    }

    private void Slice(Vector3 direction, float force)
    {
        if (isSliced) return;

        isSliced = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(points);
            GameManager.Instance.ShowFloatingText(transform.position, "+" + points, new Color(0.1f, 0.6f, 0.2f));
        }

        Vector3 originalVelocity = fruitRigidbody.linearVelocity;

        // Hide the whole snack
        whole.SetActive(false);

        // Create the sliced model in the scene
        GameObject slicedInstance = Instantiate(sliced, transform.position, Quaternion.identity);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        slicedInstance.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // The two halves disappear after a few seconds
        slicedInstance.AddComponent<DestroyWhenOffScreen>().margin = 2f;

        // Push the two pieces apart
        Rigidbody[] pieces = slicedInstance.GetComponentsInChildren<Rigidbody>();

        for (int i = 0; i < pieces.Length; i++)
        {
            Rigidbody piece = pieces[i];

            // Make sure physics is enabled
            piece.isKinematic = false;
            piece.useGravity = true;

            // Prevent excessive air resistance
            piece.linearDamping = 0f;
            piece.angularDamping = 0.05f;

            // Inherit original snack movement
            piece.linearVelocity = originalVelocity;

            // Separate the two halves
            Vector3 separationDirection = (i == 0)
                ? -direction.normalized
                : direction.normalized;

            piece.AddForce(
                separationDirection * force * 2f + Vector3.up * 2f,
                ForceMode.Impulse
            );

            // Rotate the sliced pieces
            piece.AddTorque(
                Random.Range(-3f, 3f),
                Random.Range(-3f, 3f),
                Random.Range(-5f, 5f),
                ForceMode.Impulse
            );
        }

        if (juiceEffect != null)
        {
            ParticleSystem effect = Instantiate(
                juiceEffect,
                transform.position,
                Quaternion.identity
            );

            effect.Play();
            Destroy(effect.gameObject, 2f);
        }

        Destroy(gameObject);
    }
}