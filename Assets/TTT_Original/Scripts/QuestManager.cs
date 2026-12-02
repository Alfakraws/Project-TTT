using DG.Tweening;
using TMPro;
using UnityEngine;

public enum EnemyType { BulletEnemy1, BulletEnemy2, ChaseEnemy1, ChaseEnemy2 }

[System.Serializable]
public class Quest
{
    public string questName;
    public bool isKillQuest;       // ticked = kill quest, unticked = collect quest
    public EnemyType enemyType;    // used if isKillQuest is ticked
    public TreatType candyType;      // used if isKillQuest is NOT ticked
    public int amountNeeded = 5;
    public int rewardSpooklesAmount = 50;

    [HideInInspector] public int current;
    [HideInInspector] public bool active;
    [HideInInspector] public bool done;
}

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public Quest[] quests;   // fill these in the Inspector

    [Header("Quest UI Section")]
    public TMP_Text questText;
    [SerializeField] private RectTransform questPanel;

    public bool isQuestVisible { get; private set; } = false;

    [SerializeField] private float questAnimationDuration = 0.5f;
    [SerializeField] private Vector3 questHiddenPosition = new Vector3(0, -800, 0);
    [SerializeField] private Vector3 questVisiblePosition = Vector3.zero;

    void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        isQuestVisible = false;

        if (questPanel != null)
            questPanel.localPosition = questHiddenPosition;

        UpdateUI();
    }

    public void OpenQuestPanel()
    {
        if (questPanel == null)
            return;

        questPanel.DOKill();

        if (!isQuestVisible)
        {
            questPanel.DOLocalMove(
                questVisiblePosition,
                questAnimationDuration
            ).SetEase(Ease.InOutQuad);

            isQuestVisible = true;
        }
    }

    public void CloseQuestPanel()
    {
        if (questPanel == null)
            return;

        questPanel.DOKill();

        if (isQuestVisible)
        {
            questPanel.DOLocalMove(
                questHiddenPosition,
                questAnimationDuration
            ).SetEase(Ease.InOutQuad);

            isQuestVisible = false;
        }
    }

    void UpdateUI()
    {
        if (questText == null) return;

        string text = "";

        foreach (Quest q in quests)
        {
            if (q.active)
                text += q.questName + ": " + q.current + "/" + q.amountNeeded + "\n";
        }

        questText.text = text;
    }

    bool AnyQuestActive()
    {
        foreach (Quest q in quests)
        {
            if (q.active) return true;
        }
        return false;
    }

    public bool StartQuest(int index)
    {
        if (index < 0 || index >= quests.Length)
        {
            Debug.Log("Bad quest index: " + index);  
            return false;
        }

        if (AnyQuestActive())
        {
            Debug.Log("Finish your current quest first!");
            OpenQuestPanel();
            return false;  
        }

        Quest q = quests[index];
        if (q.active) return false;

        q.current = 0;
        q.active = true;
        q.done = false;
        Debug.Log("Quest started: " + q.questName);
        UpdateUI();
        OpenQuestPanel();
        return true;   
    }

    public void AddKill(EnemyType type)
    {
        foreach (Quest q in quests)
        {
            if (q.active && q.isKillQuest && q.enemyType == type)
            {
                q.current++;
                CheckQuest(q);
            }
        }
    }

    public void AddCandy(TreatType type)
    {
        foreach (Quest q in quests)
        {
            if (q.active && !q.isKillQuest && q.candyType == type)
            {
                q.current++;
                CheckQuest(q);
            }
        }
    }

    void CheckQuest(Quest q)
    {
        Debug.Log(q.questName + ": " + q.current + "/" + q.amountNeeded);

        if (q.current >= q.amountNeeded)
        {
            Debug.Log("Quest complete: " + q.questName);
            TradingSystem.Instance?.AddSpookles(q.rewardSpooklesAmount);
            q.active = false;
            q.done = true;

            
            if (questText != null) questText.text = q.questName + ": DONE";
            DOVirtual.DelayedCall(1.5f, () => { if (!AnyQuestActive()) CloseQuestPanel(); });
            return;  
        }

        UpdateUI();  
    }
}