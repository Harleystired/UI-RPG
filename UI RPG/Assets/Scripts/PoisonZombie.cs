using UnityEngine;

public class PoisonZombie : Enemy
{
    [SerializeField] private float poisonDamage;
    [SerializeField] private int poisonTurns;

    private int currentPoisonTurns = 0;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    public override void Attack(Characters toHit)
    {
        float damage = Random.Range(minDamage, maxDamage);

        Debug.Log("Poison zombie attacks!");

        toHit.TakeDamage(damage);

        // Apply poison effect
        currentPoisonTurns = poisonTurns;
    }

    public void ApplyPoison(Characters target)
    {
        if (currentPoisonTurns > 0)
        {
            Debug.Log("Poison deals extra damage!");
            target.TakeDamage(poisonDamage);
            currentPoisonTurns--;
        }
    }
}
