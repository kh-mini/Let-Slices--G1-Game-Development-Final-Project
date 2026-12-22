
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Spawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] fruitPrefabs;
    public GameObject platePrefab;

    [Header("Spawn Settings")]
    [Range(0f, 1f)]
    public float plateChance = 0.08f;

    public float minSpawnDelay = 0.5f;
    public float maxSpawnDelay = 1.2f;

    [Header("Launch Settings")]
    public float minForce = 15f;
    public float maxForce = 20f;
    public float minAngle = -15f;
    public float maxAngle = 15f;
    public float maxLifetime = 5f;

    private BoxCollider spawnArea;

    private void Awake()
    {
        spawnArea = GetComponent<BoxCollider>();
    }

    private void OnEnable()
    {
        StartCoroutine(Spawn());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator Spawn()
    {
        yield return new WaitForSeconds(1f);

        while (true)
        {
            if (fruitPrefabs == null || fruitPrefabs.Length == 0)
                yield break;

            GameObject prefab;

            if (platePrefab != null && Random.value < plateChance)
            {
                prefab = platePrefab;
            }
            else
            {
                prefab = fruitPrefabs[
                    Random.Range(0, fruitPrefabs.Length)
                ];
            }

            Bounds bounds = spawnArea.bounds;

            Vector3 position = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                0f
            );

            Quaternion rotation = Quaternion.Euler(
                0f,
                0f,
                Random.Range(minAngle, maxAngle)
            );

            GameObject spawnedObject = Instantiate(prefab, position, rotation);

            Destroy(spawnedObject, maxLifetime);

            Rigidbody rb = spawnedObject.GetComponent<Rigidbody>();

            if (rb != null)
            {
                float force = Random.Range(minForce, maxForce);
                rb.AddForce(spawnedObject.transform.up * force, ForceMode.Impulse);
            }

            yield return new WaitForSeconds(
                Random.Range(minSpawnDelay, maxSpawnDelay)
            );
        }
    }
}
