
using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Header("Snack Settings")]
    public GameObject whole;
    public GameObject sliced;
    public int points = 10;

    [Header("Effects")]
    public ParticleSystem juiceEffect;

    private Rigidbody fruitRigidbody;
    private Collider fruitCollider;
    private bool isSliced;

    private void Awake()
    {
        fruitRigidbody = GetComponent<Rigidbody>();
        fruitCollider = GetComponent<Collider>();

        if (juiceEffect == null)
            juiceEffect = GetComponentInChildren<ParticleSystem>(true);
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
            GameManager.Instance.AddScore(points);

        Vector3 originalVelocity = fruitRigidbody.linearVelocity;

        // Hide the whole snack.
        whole.SetActive(false);

        // Create a separate sliced model in the scene.
        GameObject slicedInstance = Instantiate(
            sliced,
            sliced.transform.position + transform.position - transform.position,
            sliced.transform.rotation
        );

        slicedInstance.transform.position = transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        slicedInstance.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Apply force to the two pieces.
        Rigidbody[] pieces = slicedInstance.GetComponentsInChildren<Rigidbody>();

        for (int i = 0; i < pieces.Length; i++)
{
    Rigidbody piece = pieces[i];

    piece.isKinematic = false;
    piece.linearVelocity = originalVelocity;

    // Left and right pieces move in opposite directions.
    Vector3 separationDirection = (i == 0)
        ? -direction.normalized
        : direction.normalized;

    piece.AddForce(
        separationDirection * force * 2f + Vector3.up * 2f,
        ForceMode.Impulse
    );

    // Add a little rotation.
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
