using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestsManager : MonoBehaviour
{
    public Image _questPanel;
    public int currentLevel = 1;
    private List<Quest> allQuests = new List<Quest>();
    public GameObject questTextPrefab;

    // The lines currently shown in the panel, so they can be removed again.
    private readonly List<GameObject> questLines = new List<GameObject>();
    private bool allDoneShown;


    public void Awake()
    {
        Level1Quests();
        _questPanel = GetComponent<Image>();
    }

    public void Start()
    {
        FillQuestPanel();
    }

    public void Level1Quests()
    {
        Quest quest1 = new Quest();
        quest1.title = "Steal doritos";
        quest1.level = 1;
        quest1.state = Quest.QuestState.Inactive;

        Quest quest2 = new Quest();
        quest2.title = "Fly";
        quest2.level = 1;
        quest2.state = Quest.QuestState.Inactive;

        Quest quest3 = new Quest();
        quest3.title = "Shout at people";
        quest3.level = 1;
        quest3.state = Quest.QuestState.Inactive;

        allQuests.Add(quest1);
        allQuests.Add(quest2);
        allQuests.Add(quest3);
    }

    public void FillQuestPanel()
    {
        foreach (Quest quest in allQuests)
        {
            if (quest.level == currentLevel)
            {
                GameObject questUI = Instantiate(questTextPrefab, _questPanel.transform);
                questLines.Add(questUI);
                if (quest.state == Quest.QuestState.Completed)
                {
                    questUI.GetComponent<TMP_Text>().text = "• " + "<s>" + quest.title + "</s>";
                    quest.text = questUI.GetComponent<TMP_Text>();
                } else {
                    questUI.GetComponent<TMP_Text>().text = "• " + quest.title;
                    quest.text = questUI.GetComponent<TMP_Text>();
                }
            }
        }
    }

    private void UpdateQuestPanel()
    {
        // Nothing to do until every quest of the current level is completed.
        foreach (Quest quest in allQuests)
        {
            if (quest.level == currentLevel && quest.state != Quest.QuestState.Completed)
            {
                return;
            }
        }

        bool hasNextLevel = allQuests.Exists(quest => quest.level == currentLevel + 1);
        if (hasNextLevel)
        {
            ClearQuestPanel();
            currentLevel++;
            FillQuestPanel();
        }
        else if (!allDoneShown)
        {
            // Last level: keep the crossed-out list and tell the player it is finished.
            allDoneShown = true;
            GameObject doneLine = Instantiate(questTextPrefab, _questPanel.transform);
            doneLine.GetComponent<TMP_Text>().text = "All done!";
            questLines.Add(doneLine);
        }
    }

    private void ClearQuestPanel()
    {
        foreach (GameObject line in questLines)
        {
            Destroy(line);
        }
        questLines.Clear();
        foreach (Quest quest in allQuests)
        {
            quest.text = null;
        }
    }

    public void CompleteQuest(string questTitle) {
        foreach (Quest quest in allQuests) {
            if (quest.title == questTitle && quest.state != Quest.QuestState.Completed) {
                quest.CompleteQuest();
                UpdateQuestPanel();
                return;
            }
        }
    }
}