using UnityEngine;
using UnityEngine.SceneManagement;

// Time.timeScale and the cursor lock are global and survive scene changes.
// Without this reset the Game Over screen opens with the cursor still locked
// (its buttons cannot be clicked), and leaving a paused game keeps time frozen.
public static class SceneStateReset
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;

        Time.timeScale = 1f;

        // Gameplay scenes lock the cursor themselves (ThirdPersonCam); every other scene is a menu.
        if (GameObject.FindGameObjectWithTag("Player") == null)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
