using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Singleton: มี instance เดียวในเกม ให้ Player/Enemy/ระบบอื่นเรียกอัปเดต UI ได้จาก GameManager.Instance
// โดยไม่ต้องลาก reference ของ UI ไปส่งต่อกันไปมาระหว่าง object
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Energy Settings")]
    [SerializeField] private int currentEnergy;
    public int CurrentEnergy => currentEnergy;
    [SerializeField] private int maxEnergy;
    [SerializeField] private float energyRegenRate = 1f;
    private float energyRegenAccumulator;

    [Header("Health UI")]
    [SerializeField] private Image healthFillImage; // ตั้ง Image Type = Filled ใน Inspector แล้วปรับ fillAmount (0-1) แทนการใช้ Slider
    [SerializeField] private TextMeshProUGUI healthText;
    [Header("Energy UI")]
    [SerializeField] private Image energyFillImage;
    [SerializeField] private TextMeshProUGUI energyText;

    private void Awake()
    {
        // กันไม่ให้มี GameManager ซ้ำสองตัวในซีนเดียวกัน ถ้ามีอยู่แล้วให้ทำลายตัวที่เพิ่งสร้างทิ้ง
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        currentEnergy = maxEnergy;
        UpdateEnergyUI(currentEnergy, maxEnergy);
    }

    private void FixedUpdate()
    {
        if (currentEnergy >= maxEnergy)
        {
            energyRegenAccumulator = 0f;
            return;
        }

        energyRegenAccumulator += energyRegenRate * Time.fixedDeltaTime;

        if (energyRegenAccumulator >= 1f)
        {
            int energyToRestore = Mathf.FloorToInt(energyRegenAccumulator);

            currentEnergy = Mathf.Min(currentEnergy + energyToRestore, maxEnergy);
            energyRegenAccumulator -= energyToRestore;

            UpdateEnergyUI(currentEnergy, maxEnergy);
        }
    }

    public void UpdateHealthUI(int currentHp, int maxHp)
    {
        Debug.Log("Update Health Working");
        if (healthFillImage != null && maxHp > 0)
        {
            healthFillImage.fillAmount = (float)currentHp / maxHp;
        }
        if (healthText != null)
        {
            healthText.text = $"{currentHp} / {maxHp}";
        }
    }

    public void UpdateEnergyUI(int currentEnergy, int maxEnergy)
    {
        Debug.Log("Update Energy Working");
        if (energyFillImage != null)
        {
            energyFillImage.fillAmount = (float)currentEnergy / maxEnergy;
        }
        if (energyText != null)
        {
            energyText.text = $"{currentEnergy} / {maxEnergy}";
        }
    }

    public bool IsEnergyEnough(int energyCost)
    {
        if (energyCost <= currentEnergy)
            return true;
        else return false;
    }

    public void ConsumeEnergy(int energyCost)
    {
        if (IsEnergyEnough(energyCost))
        {
            currentEnergy -= energyCost;
        }
        else 
            Debug.Log("Not enough energy");
        UpdateEnergyUI(currentEnergy, maxEnergy);
    }

    public bool TrySpendSpookles(float amount)
    {
        if (amount < 0 || TradingSystem.Instance.Spookles < amount)
            return false;

        TradingSystem.Instance.spookles -= amount;

        InventoryUI.Instance?.UpdateSpooklesText(TradingSystem.Instance.Spookles);

        return true;
    }

    public void AddSpookles(float amount)
    {
        if (amount <= 0)
            return;

        TradingSystem.Instance.spookles += amount;

        InventoryUI.Instance?.UpdateSpooklesText(TradingSystem.Instance.Spookles);
    }
}
