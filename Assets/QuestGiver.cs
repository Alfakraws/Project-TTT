using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    [SerializeField] private GameObject promptUI;
    [SerializeField] private int questIndex = 0;   // first quest this NPC gives
    bool playerNear = false;

    void Update()
    {
        if (playerNear && Input.GetKeyDown(KeyCode.R))
        {
            GiveQuest();
        }
    }

    public void GiveQuest()
    {
        bool started = QuestManager.Instance.StartQuest(questIndex);   // now returns true/false

        if (started)
        {
            questIndex = (questIndex + 1) % QuestManager.Instance.quests.Length;   // loops through all quests
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = true;
        if (promptUI != null) promptUI.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = false;
        if (promptUI != null) promptUI.SetActive(false);
    }
}