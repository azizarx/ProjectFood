using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("UI References")]
    public Button playButton;

    [Header("Settings")]
  [Tooltip("Name of the first scene to load")]
    public string firstSceneName = "Stage-1-1";

    private void Start()
    {
        if (playButton != null)
      {
            playButton.onClick.AddListener(OnPlayClicked);
        }
    }

    public void OnPlayClicked()
    {
   SceneManager.LoadScene(firstSceneName);
    }
}
