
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
                {
                    GameManager.Instance.ShowFloatingText(transform.position, "BOOM!", new Color(0.85f, 0.1f, 0.1f), 1.5f);
                    GameManager.Instance.LoseKnife();
                }
            }
        }
    }
}
