using UnityEngine;

public class TreatDrop : MonoBehaviour
{
    [SerializeField] private TreatType treatType;
    [SerializeField] private float rotateSpeed = 50f;

    private void Update()
    {
        transform.localRotation = Quaternion.Euler(0f, Time.time * rotateSpeed, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            TradingSystem.Instance?.AdjustTreatType(treatType, 1);
            TradingSystem.Instance?.UpdateCurrentQuantityTexts();
            QuestManager.Instance?.AddCandy(treatType);
            Destroy(gameObject);
        }
    }
}
