
using UnityEngine;

public class ObjectGenerator : MonoBehaviour
{
    [Header("Cake Settings")]
    [SerializeField] private GameObject[] cakePrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float spawnXRange = 3.5f;
    [SerializeField] private float spawnY = -5.5f;

    [Header("Launch Settings")]
    [SerializeField] private float minUpForce = 9f;
    [SerializeField] private float maxUpForce = 12f;
    [SerializeField] private float horizontalForce = 2f;
    [SerializeField] private float rotationForce = 5f;

    private void Start()
    {
        InvokeRepeating(
            nameof(SpawnCake),
            1f,
            spawnInterval
        );
    }

    private void SpawnCake()
    {
        if (cakePrefabs.Length == 0)
            return;

        // Random horizontal spawn position
        float randomX = Random.Range(
            -spawnXRange,
            spawnXRange
        );

        Vector3 spawnPosition = new Vector3(
            randomX,
            spawnY,
            0f
        );

        // Select a random cake prefab
        int randomIndex = Random.Range(
            0,
            cakePrefabs.Length
        );

        GameObject cake = Instantiate(
            cakePrefabs[randomIndex],
            spawnPosition,
            Quaternion.identity
        );

        // Apply physics
        Rigidbody rb = cake.GetComponent<Rigidbody>();

        if (rb != null)
        {
            float upwardForce = Random.Range(
                minUpForce,
                maxUpForce
            );

            float sidewaysForce = Random.Range(
                -horizontalForce,
                horizontalForce
            );

            Vector3 launchDirection = new Vector3(
                sidewaysForce,
                upwardForce,
                0f
            );

            rb.AddForce(
                launchDirection,
                ForceMode.Impulse
            );

            rb.AddTorque(
                Vector3.forward * Random.Range(
                    -rotationForce,
                    rotationForce
                ),
                ForceMode.Impulse
            );
        }
    }
}
