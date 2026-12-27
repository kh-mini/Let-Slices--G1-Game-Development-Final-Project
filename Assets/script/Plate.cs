
using UnityEngine;

public class Plate : MonoBehaviour
{
    private bool alreadyHit;

    private void OnTriggerEnter(Collider other)
    {
        if (alreadyHit) return;

        if (other.CompareTag("Player"))
        {
            Blade blade = other.GetComponent<Blade>();

            if (blade != null && blade.slicing)
            {
                alreadyHit = true;

                GetComponent<Collider>().enabled = false;

                if (GameManager.Instance != null)
                    GameManager.Instance.LoseKnife();
            }
        }
    }
}
