using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class exitButton : MonoBehaviour
{
    // Called when we click the "Play" button.
    public void exitButtonStart()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // A browser tab cannot be closed from inside the game: leave to the main menu instead.
        const int mainMenuScene = 2;
        if (SceneManager.GetActiveScene().buildIndex != mainMenuScene) SceneManager.LoadScene(mainMenuScene);
#else
        Application.Quit();
#endif
    }
}
