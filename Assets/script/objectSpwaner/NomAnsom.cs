using UnityEngine;

public class NomAnsom : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject NomAnsomObject;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        NomAnsomObject.SetActive(true);
        NomAnsomObject.transform.position = new Vector3(Random.Range(-2.5f, 2.5f), Random.Range(-4.5f, 4.5f), 0);
        NomAnsomObject.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
    }
}
 