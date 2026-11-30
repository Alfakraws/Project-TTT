using System.Collections.Generic;
using UnityEngine;

public class Player : Character
{
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private float interactRange = 2f;
    [SerializeField] private LayerMask interactableLayer;

    private CharacterController controller;
    private Animator animator;
    [SerializeField] private float gravity = -19.62f;
    [SerializeField] private float jumpHeight = 1.5f;
    private Vector3 velocity;
    private bool isGrounded;

    [Header("Equipment")]
    [SerializeField] private Transform weaponSocket; // จุดยึดที่มือขวา (child ของ bone มือขวา)
    [SerializeField] private Transform shieldSocket; // จุดยึดที่มือซ้าย (child ของ bone มือซ้าย)
    [SerializeField] private EquipmentSO equippedWeapon;
    [SerializeField] private EquipmentSO equippedShield;
    private GameObject equippedWeaponModel;
    private GameObject equippedShieldModel;

    [Header("Ability Settings")]
    [SerializeField] private float cooldownDuration = 5f;
    [SerializeField] private float abilityDuration = 2f;
    [SerializeField] private int energyCost;
    [SerializeField] private GameObject abilityGameObject;

    private float cooldownTimer;
    private float abilityTimer;
    private bool isAbilityActive;

    private sealed class ActiveBuff
    {
        public statType TargetStat;
        public int Amount;
        public bool IsPermanent;
        public float RemainingDuration;
    }

    private readonly List<ActiveBuff> activeBuffs = new List<ActiveBuff>();

    protected override void Start()
    {
        base.Start();
        Debug.Log($"{IdentityName} has entered the game!");
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        // ตั้งค่า UI เลือดให้ตรงกับสถานะเริ่มต้นของ Player ตั้งแต่ตอนเข้าเกม (exp/level เริ่มต้นถูกตั้งค่าโดย GameManager เอง)
        Debug.Log($"HP is {Hp}/{MaxHp}");
        GameManager.Instance.UpdateHealthUI(Hp, MaxHp);

        abilityGameObject.SetActive(false);
        isAbilityActive = false;
    }
    void Update()
    {
        UpdateBuffs();

        // Ability cooldown
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        // Ability duration
        if (isAbilityActive)
        {
            abilityTimer -= Time.deltaTime;

            if (abilityTimer <= 0f)
            {
                abilityGameObject.SetActive(false);
                isAbilityActive = false;
            }
        }

        // Ability input
        if (Input.GetKeyDown(KeyCode.Q))
        {
            UseAbility();
        }

        Vector3 currentVelocity = velocity;
        currentVelocity.y += gravity * Time.deltaTime;
        velocity = currentVelocity;
        controller.Move(velocity * Time.deltaTime);

        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            currentVelocity = velocity;
            currentVelocity.y = -2f;
            velocity = currentVelocity;
        }

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).normalized;

        Movement(moveDirection);
        Turn(moveDirection);
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                Jump();
            }
            else
            {
                Debug.Log("Cannot jump: CharacterController is not grounded.");
            }
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            Interaction();
        }
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position + transform.up * 0.8f, transform.forward, out hit, attackRange))
            {
                IDamageable target = hit.collider.GetComponent<IDamageable>();
                if (target != null)
                {
                    animator.SetTrigger("Attack");
                    Attack(target);
                }
            }
        }
    }

    public void Movement(Vector3 moveDirection)
    {
        controller.Move(moveDirection * movementSpeed * Time.deltaTime);
        animator.SetFloat("MoveSpeed", moveDirection.magnitude);
    }

    public void Turn(Vector3 moveDirection)
    {
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    public void Jump()
    {
        Vector3 currentVelocity = velocity;
        currentVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity = currentVelocity;
        animator.SetTrigger("Jump");
    }

    void Interaction()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position + transform.up * 0.8f, transform.forward, out hit, interactRange, interactableLayer))
        {
            Debug.Log("Interacted with: " + hit.collider.name);
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {
                interactable.Use(this);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position + transform.up * 0.8f, transform.forward * interactRange);
    }

    //public void Equip(EquipmentSO equipment)
    //{
    //    if (equipment == null) return;

    //    if (equipment.slot == EquipSlot.Weapon)
    //    {
    //        if (equippedWeapon != null)
    //        {
    //            // ถอด bonus ของเดิมออกก่อน ป้องกันสวมทับแล้วค่าพลังบวกซ้อนกันไม่รู้จบ
    //            attackPoints -= equippedWeapon.bonusAttack;
    //            defensePoints -= equippedWeapon.bonusDefense;
    //        }
    //        if (equippedWeaponModel != null)
    //        {
    //            Destroy(equippedWeaponModel);
    //        }

    //        equippedWeapon = equipment;
    //        equippedWeaponModel = SpawnModel(equipment.modelPrefab, weaponSocket);
    //    }
    //    else
    //    {
    //        if (equippedShield != null)
    //        {
    //            attackPoints -= equippedShield.bonusAttack;
    //            defensePoints -= equippedShield.bonusDefense;
    //        }
    //        if (equippedShieldModel != null)
    //        {
    //            Destroy(equippedShieldModel);
    //        }

    //        equippedShield = equipment;
    //        equippedShieldModel = SpawnModel(equipment.modelPrefab, shieldSocket);
    //    }

    //    attackPoints += equipment.bonusAttack;
    //    defensePoints += equipment.bonusDefense;

    //    Debug.Log($"{IdentityName} equipped {equipment.itemName} (+{equipment.bonusAttack} ATK, +{equipment.bonusDefense} DEF).");
    //}

    //private GameObject SpawnModel(GameObject modelPrefab, Transform socket)
    //{
    //    if (modelPrefab == null || socket == null) return null;

    //    GameObject model = Instantiate(modelPrefab, socket);
    //    model.transform.SetLocalPositionAndRotation(Vector3.zero, modelPrefab.transform.localRotation);
    //    return model;
    //}

    public override void TakeDamage(int damage, Character attacker)
    {
        base.TakeDamage(damage, attacker);
        Debug.Log("Player taken " + damage + " by " + attacker);
        GameManager.Instance.UpdateHealthUI(Hp, MaxHp);
        if (Hp > 0)
        {
            animator.SetTrigger("Hit");
        }
        else
        {
            animator.SetBool("isDead", true);
        }
    }

    public override void Heal(int amount)
    {
        base.Heal(amount);
        GameManager.Instance.UpdateHealthUI(Hp, MaxHp);
    }

    public void ReceiveBuff(statType targetStat, int buffAmount, bool isPermanent, float buffDuration)
    {
        if (buffAmount <= 0)
        {
            Debug.LogWarning("A buff must have a positive amount.");
            return;
        }

        if (!isPermanent && buffDuration <= 0f)
        {
            Debug.LogWarning("A temporary buff must have a duration greater than zero.");
            return;
        }

        ActiveBuff buff = new ActiveBuff
        {
            TargetStat = targetStat,
            Amount = buffAmount,
            IsPermanent = isPermanent,
            RemainingDuration = buffDuration
        };

        ApplyBuffAmount(buff.TargetStat, buff.Amount);
        activeBuffs.Add(buff);
        Debug.Log($"{IdentityName} received a {(isPermanent ? "permanent" : $"{buffDuration:0.##} second")} {targetStat} buff (+{buffAmount}).");
    }

    private void UpdateBuffs()
    {
        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            ActiveBuff buff = activeBuffs[i];
            if (buff.IsPermanent)
            {
                continue;
            }

            buff.RemainingDuration -= Time.deltaTime;
            if (buff.RemainingDuration <= 0f)
            {
                ApplyBuffAmount(buff.TargetStat, -buff.Amount);
                activeBuffs.RemoveAt(i);
                Debug.Log($"{IdentityName}'s {buff.TargetStat} buff expired.");
            }
        }
    }

    private void ApplyBuffAmount(statType targetStat, int amount)
    {
        switch (targetStat)
        {
            case statType.maxHP:
                MaxHp = Mathf.Max(1, MaxHp + amount);
                Hp = Mathf.Min(Hp, MaxHp);
                GameManager.Instance.UpdateHealthUI(Hp, MaxHp);
                break;
            case statType.attack:
                attackPoints += amount;
                break;
            case statType.defense:
                defensePoints += amount;
                break;
        }
    }

    private void UseAbility()
    {
        // Check if ability is available
        if (cooldownTimer > 0f || isAbilityActive)
            return;

        // Check energy
        if (!GameManager.Instance.IsEnergyEnough(energyCost))
            return;

        // Consume energy
        GameManager.Instance.ConsumeEnergy(energyCost);

        // Activate ability
        abilityGameObject.SetActive(true);
        isAbilityActive = true;

        // Start timers
        abilityTimer = abilityDuration;
        cooldownTimer = cooldownDuration;

        Debug.Log("Ability activated!");
    }

    public void ApplyEquipmentStats(
    int maxHpBonus,
    int attackBonus,
    int defenseBonus)
    {
        MaxHp = Mathf.Max(1, MaxHp + maxHpBonus);
        Hp = Mathf.Min(Hp, MaxHp);

        attackPoints += attackBonus;
        defensePoints += defenseBonus;

        GameManager.Instance.UpdateHealthUI(Hp, MaxHp);
    }
}
