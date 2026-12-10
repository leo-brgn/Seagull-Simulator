using System;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sits on the "Save" and "Load game" buttons of the pause menu.
public class GameManager : MonoBehaviour
{
    public Text avisoText;

    private TMP_Text buttonLabel;
    private string buttonLabelText;
    private Coroutine statusRoutine;

    [System.Serializable]
    public class PlayerData
    {
        public float playerPosX;
        public float playerPosY;
        public float playerPosZ;
        public int playerScore;

        public PlayerData(float posX, float posY, float posZ, int score)
        {
            playerPosX = posX;
            playerPosY = posY;
            playerPosZ = posZ;
            playerScore = score;
        }
    }

    private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "savegame.json");

    private void Awake()
    {
        buttonLabel = GetComponentInChildren<TMP_Text>(true);
        if (buttonLabel != null) buttonLabelText = buttonLabel.text;
    }

    private void OnDisable()
    {
        // The menu can close while a status is showing: put the label back.
        statusRoutine = null;
        if (buttonLabel != null) buttonLabel.text = buttonLabelText;
        if (avisoText != null) avisoText.text = "";
    }

    // Called when we click the "save" button.
    public void SaveGame()
    {
        // This component sits on the button, so its own transform is the button, not the seagull.
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            ShowStatus("No player");
            return;
        }

        Vector3 playerPosition = player.transform.position;
        PlayerData playerData = new PlayerData(playerPosition.x, playerPosition.y, playerPosition.z, 100);

        try
        {
            File.WriteAllText(SaveFilePath, JsonUtility.ToJson(playerData));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not write " + SaveFilePath + ": " + e.Message);
            ShowStatus("Save failed");
            return;
        }

        ShowStatus("Saved!");
    }

    // Called when we click the "load" button.
    public void LoadGame()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            ShowStatus("No player");
            return;
        }

        PlayerData playerData = null;
        try
        {
            if (File.Exists(SaveFilePath))
                playerData = JsonUtility.FromJson<PlayerData>(File.ReadAllText(SaveFilePath));
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not read " + SaveFilePath + ": " + e.Message);
        }

        if (playerData == null)
        {
            ShowStatus("No save");
            return;
        }

        Vector3 position = new Vector3(playerData.playerPosX, playerData.playerPosY, playerData.playerPosZ);
        Rigidbody body = player.GetComponent<Rigidbody>();
        if (body != null)
        {
            // Without this the seagull keeps the speed it had before loading.
            body.velocity = Vector3.zero;
            body.position = position;
        }

        player.transform.position = position;

        ShowStatus("Loaded!");
    }

    private void ShowStatus(string message)
    {
        if (statusRoutine != null) StopCoroutine(statusRoutine);

        // avisoText is not assigned in the GUI prefab: fall back to the button's own label.
        if (avisoText != null) avisoText.text = message;
        else if (buttonLabel != null) buttonLabel.text = message;

        if (isActiveAndEnabled) statusRoutine = StartCoroutine(HideStatus());
    }

    private IEnumerator HideStatus()
    {
        // Realtime: the pause menu runs with Time.timeScale = 0.
        yield return new WaitForSecondsRealtime(2f);
        statusRoutine = null;
        if (avisoText != null) avisoText.text = "";
        if (buttonLabel != null) buttonLabel.text = buttonLabelText;
    }
}
