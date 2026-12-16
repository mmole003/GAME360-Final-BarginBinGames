
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        Button playButton = root.Q<Button>("playButton");
        Button quitButton = root.Q<Button>("quitButton");

        playButton.clicked += PlayGame;
        quitButton.clicked += QuitGame;
    }

    private void PlayGame()
    {
        SceneManager.LoadScene("Level");
    }

    private void QuitGame()
    {
        Application.Quit();

        Debug.Log("Game is quitting!");
    }
}
