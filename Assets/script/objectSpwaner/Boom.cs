using UnityEngine;

public class Boom : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private GameObject BoomObject;
    void Start()
    {
        BoomObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
