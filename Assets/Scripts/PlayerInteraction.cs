using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    public SeagullInputs _input;
    public InventoryManager _inventory;
    public GameObject _helpText;
    public float interactionDistance = 2.0f;

    // Shouting (F): people within this distance hear it, which completes "Shout at people".
    public float shoutRange = 10f;

    private TMP_Text _helpLabel;
    private Sounds _sounds;
    private QuestsManager _quests;
    private float _nextShoutTime;

    void Start() {
        if (_input == null)
        {
            _input = gameObject.GetComponent<SeagullInputs>();
            if (_input == null)
            {
                Debug.LogError("SeagullInputs not found");
            }
        }
        if (_helpText == null)
        {
            // Two objects are called "HelpText": the prompt under the canvas and the controls list.
            _helpText = GameObject.Find("Canvas/HelpText");
            if (_helpText == null) _helpText = GameObject.Find("HelpText");
            if (_helpText == null)
            {
                Debug.LogError("HelpText not found");
            }
        }
        if (_helpText != null) _helpLabel = _helpText.GetComponent<TMP_Text>();

        _sounds = GetComponent<Sounds>();
        GameObject questsObject = GameObject.Find("QuestsManager");
        if (questsObject != null) _quests = questsObject.GetComponent<QuestsManager>();
    }

    private void LateUpdate() {

        RaycastHit hit;
        Vector3 startPosition = transform.position + transform.up * 0.1f;

        bool canInteract = Physics.Raycast(startPosition, transform.forward, out hit, interactionDistance)
                           && hit.collider.CompareTag("Interactable");

        // Also clear the prompt when the seagull now faces something else, e.g. a wall.
        if (_helpLabel != null) _helpLabel.text = canInteract ? "Press E to interact" : "";

        if (canInteract && Input.GetKeyDown(KeyCode.E)) // Touche d'interaction, par exemple E
        {
            Interactable interactable = hit.collider.GetComponent<Interactable>();
            if (interactable != null)
            {
                interactable.Interact();
            }
        }

        if (_input != null && _input.shout)
        {
            _input.shout = false;
            Shout();
        }
    }

    private void Shout()
    {
        // Not while paused, and not on top of a shout that is still playing.
        if (Time.timeScale == 0f || Time.time < _nextShoutTime) return;

        AudioClip clip = _sounds != null ? _sounds.ShoutClip : null;
        if (clip != null)
        {
            // Not positional, so it is as loud as the same call at the start of the level.
            _sounds.PlayVoice(clip);
            _nextShoutTime = Time.time + clip.length;
        }
        else
        {
            _nextShoutTime = Time.time + 1f;
        }

        if (_quests == null) return;
        foreach (RandomMovement person in FindObjectsOfType<RandomMovement>())
        {
            if (Vector3.Distance(person.transform.position, transform.position) <= shoutRange)
            {
                _quests.CompleteQuest("Shout at people");
                break;
            }
        }
    }
}
