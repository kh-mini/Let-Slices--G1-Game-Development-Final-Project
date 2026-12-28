
using UnityEngine;

public class Blade : MonoBehaviour
{
    [Header("Blade Settings")]
    public float sliceForce = 5f;
    public float minSliceVelocity = 0.01f;

    private Camera mainCamera;
    private Collider sliceCollider;
    private TrailRenderer sliceTrail;

    public Vector3 direction { get; private set; }
    public bool slicing { get; private set; }

    private void Awake()
    {
        mainCamera = Camera.main;
        sliceCollider = GetComponent<Collider>();
        sliceTrail = GetComponentInChildren<TrailRenderer>();
    }

    private void OnEnable()
    {
        StopSlice();
    }

    private void OnDisable()
    {
        StopSlice();
    }

   private void Update()
 {
    if (Time.timeScale == 0f)
    {
        StopSlice();
        return;
    }

    if (Input.GetMouseButtonDown(0))
    {
        StartSlice();
    }
    else if (Input.GetMouseButtonUp(0))
    {
        StopSlice();
    }
    else if (slicing)
    {
        ContinueSlice();
    }
   }

    private void StartSlice()
    {
        if (mainCamera == null) return;

        Vector3 position = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0f;

        transform.position = position;

        slicing = true;
        sliceCollider.enabled = true;

        if (GameManager.Instance != null)
            GameManager.Instance.PlayCutSound();

        if (sliceTrail != null)
        {
            sliceTrail.Clear();
            sliceTrail.enabled = true;
        }

    }

    private void ContinueSlice()
    {
        Vector3 newPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        newPosition.z = 0f;

        direction = newPosition - transform.position;

        float velocity = direction.magnitude / Time.deltaTime;

        sliceCollider.enabled = velocity > minSliceVelocity;

        transform.position = newPosition;
    }

    private void StopSlice()
    {
        slicing = false;

        if (sliceCollider != null)
            sliceCollider.enabled = false;

        if (sliceTrail != null)
            sliceTrail.enabled = false;
    }
}
