
using UnityEngine;
using UnityEngine.UI;

public class PauseButtonHandler : MonoBehaviour
{
    [SerializeField] private Button pauseButton;
    [SerializeField] private PauseManager pauseManager;

    private void Start()
    {
        if (pauseButton != null && pauseManager != null)
        {
            pauseButton.onClick.AddListener(pauseManager.PauseGame);
        }
    }
}
