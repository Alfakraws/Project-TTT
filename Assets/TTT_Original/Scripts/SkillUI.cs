using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerSkillController skillController;
    [SerializeField] private GameObject skillPanel;

    [Header("UI Elements")]
    [SerializeField] private Image skillIcon;
    [SerializeField] private Image energyOverlay;
    [SerializeField] private TMP_Text keyText;
    [SerializeField] private TMP_Text energyText;

    private SkillSO displayedSkill;

    private void Awake()
    {
        if (skillController == null)
            skillController = FindFirstObjectByType<PlayerSkillController>();
    }

    private void Update()
    {
        RefreshSkillUI();
    }

    private void RefreshSkillUI()
    {
        SkillSO skill = skillController != null
            ? skillController.ActiveSkill
            : null;

        // Hide the HUD if the player has no active skill.
        if (skill == null)
        {
            skillPanel.SetActive(false);
            displayedSkill = null;
            return;
        }

        skillPanel.SetActive(true);

        // Update the icon when equipment changes.
        if (displayedSkill != skill)
        {
            displayedSkill = skill;

            skillIcon.sprite = skill.icon;
            energyOverlay.sprite = skill.icon;
            keyText.text = "[Q]";
        }

        if (GameManager.Instance == null)
            return;

        int currentEnergy = GameManager.Instance.CurrentEnergy;

        float energyProgress = skill.energyCost <= 0
            ? 1f
            : Mathf.Clamp01((float)currentEnergy / skill.energyCost);

        // Darken the icon if the skill is blocked or energy is insufficient.
        if (skillController.IsSkillBlocked)
            energyProgress = 0f;

        energyOverlay.fillAmount = 1f - energyProgress;

        if (energyText != null)
        {
            energyText.text = skillController.IsSkillBlocked
                ? "ACTIVE"
                : $"{currentEnergy}/{skill.energyCost}";
        }
    }
}