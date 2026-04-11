using UnityEngine;

public class FastZombie : Enemy
{

    public override void Attack(Characters toHit)
    {
        float damage1 = Random.Range(minDamage, maxDamage);
        float damage2 = Random.Range(minDamage, maxDamage);

        Debug.Log("Fast zombie attacks twice!");

        toHit.TakeDamage(damage1);
        toHit.TakeDamage(damage2);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
