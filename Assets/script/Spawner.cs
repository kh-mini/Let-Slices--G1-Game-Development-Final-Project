using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Spawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] fruitPrefabs;
    public GameObject[] platePrefabs;        // all the "boom" objects

    [Header("Spawn Settings")]
    public bool spawnBelowScreen = true;
    public float belowScreenOffset = 1.5f;   // how far below the screen edge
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

    [Header("Difficulty")]
    public int scorePerLevel = 100;          // score needed for each speed-up
    public float speedUpPerLevel = 0.9f;     // 0.9 = 10% shorter wait each level
    public float fastestDelay = 0.2f;        // never spawns faster than this
    public float plateChanceIncrease = 0.01f;
    public float maxPlateChance = 0.2f;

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

            int level = 0;
            if (GameManager.Instance != null && scorePerLevel > 0)
                level = GameManager.Instance.Score / scorePerLevel;

            float currentPlateChance = Mathf.Min(
                plateChance + level * plateChanceIncrease, maxPlateChance);

            // Choose a snack, or one random "boom" object
            GameObject prefab;
            bool hasPlates = platePrefabs != null && platePrefabs.Length > 0;

            if (hasPlates && Random.value < currentPlateChance)
                prefab = platePrefabs[Random.Range(0, platePrefabs.Length)];
            else
                prefab = fruitPrefabs[Random.Range(0, fruitPrefabs.Length)];

            Bounds bounds = spawnArea.bounds;
            float spawnY = Random.Range(bounds.min.y, bounds.max.y);

            if (spawnBelowScreen)
            {
                Camera cam = Camera.main;
                float dist = Mathf.Abs(cam.transform.position.z);
                float bottom = cam.ViewportToWorldPoint(new Vector3(0.5f, 0f, dist)).y;
                spawnY = bottom - belowScreenOffset;
            }

            Vector3 position = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                spawnY,
                0f
            );

            Quaternion rotation = Quaternion.Euler(0f, 0f, Random.Range(minAngle, maxAngle));

            GameObject spawnedObject = Instantiate(prefab, position, rotation);
            Destroy(spawnedObject, maxLifetime);

            Rigidbody rb = spawnedObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                float force = Random.Range(minForce, maxForce);
                rb.AddForce(spawnedObject.transform.up * force, ForceMode.VelocityChange);
            }

            float delay = Random.Range(minSpawnDelay, maxSpawnDelay)
                          * Mathf.Pow(speedUpPerLevel, level);

            yield return new WaitForSeconds(Mathf.Max(delay, fastestDelay));
        }
    }
}