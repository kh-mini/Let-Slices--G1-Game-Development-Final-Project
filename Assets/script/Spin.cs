using UnityEngine;

// Gives a spawned snack or plate a random spin as soon as it appears.
// Attach to the root of each snack prefab and the plate prefab (needs a Rigidbody).
[RequireComponent(typeof(Rigidbody))]
public class Spin : MonoBehaviour
{
    [Header("Spin speed range (degrees per second)")]
    public Vector3 minSpin = new Vector3(0f, 0f, -240f);
    public Vector3 maxSpin = new Vector3(0f, 0f, 240f);

    [Header("Extra tumble (3D look)")]
    public bool tumble = false;
    public float tumbleSpeed = 120f;

    private void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        Vector3 spin = new Vector3(
            Random.Range(minSpin.x, maxSpin.x),
            Random.Range(minSpin.y, maxSpin.y),
            Random.Range(minSpin.z, maxSpin.z)
        );

        if (tumble)
        {
            spin.x += Random.Range(-tumbleSpeed, tumbleSpeed);
            spin.y += Random.Range(-tumbleSpeed, tumbleSpeed);
        }

        // angularVelocity is in radians per second
        rb.angularVelocity = spin * Mathf.Deg2Rad;
    }
}