using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsSceneManager : MonoBehaviour
{
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}