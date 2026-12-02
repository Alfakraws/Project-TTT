using UnityEngine;

public class MobDropManager : MonoBehaviour
{
    public static MobDropManager Instance { get; private set; }

    [Header("CandyPrefab")]
    [SerializeField] private GameObject CandyCorn;
    [SerializeField] private GameObject KickCats;
    [SerializeField] private GameObject LJJCups;
    [SerializeField] private GameObject Boots;


    [SerializeField] private float CandyScatterRadius = 1f;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    public void DropCandys(Transform MonsterTransform, int CandyCornAmount, int KickCatsAmount, int LJJCupsAmount, int BootsAmount)
    {
        SpawnsCandys(CandyCorn, CandyCornAmount, MonsterTransform.position);
        SpawnsCandys(KickCats, KickCatsAmount, MonsterTransform.position);
        SpawnsCandys(LJJCups, LJJCupsAmount, MonsterTransform.position);
        SpawnsCandys(Boots, BootsAmount, MonsterTransform.position);
    }

    public void SpawnsCandys(GameObject prefab, int amount, Vector3 center)
    {
        if (prefab == null) return;

        for (int i = 0; i < amount; i++)
        {
            GameObject Candydrop = Instantiate(prefab, center, Quaternion.identity);
            if (Candydrop.TryGetComponent(out Rigidbody Rb))
            {
                Vector2 CircleSize = Random.insideUnitCircle.normalized; // random direction, full length
                Vector3 Direction = new Vector3(CircleSize.x, 0.2f, CircleSize.y);
                Rb.AddForce(Direction * Random.Range(2f, 4f), ForceMode.Impulse);
            }
        }
    }
}
