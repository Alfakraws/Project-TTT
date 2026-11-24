using System.Collections.Generic;
using UnityEngine;

public class DamageTrigger : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    private HashSet<Character> damagedEnemies = new HashSet<Character>();

    private Player player;

    private void Start()
    {
        player = FindFirstObjectByType<Player>();
    }

    private void OnEnable()
    {
        damagedEnemies.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        Character enemy = other.GetComponent<Character>();

        if (enemy == null || enemy is Player)
            return;

        Debug.Log("Enemy enters trigger");
        if (damagedEnemies.Add(enemy))
        {
            enemy.TakeDamage(damage, player);
        }
    }
}