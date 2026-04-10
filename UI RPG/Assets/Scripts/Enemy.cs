using UnityEngine;
using UnityEngine.TextCore.Text;

public class Enemy : Characters
{
    
    [SerializeField] private float minDamage, maxDamage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Attack(Characters toHit)
    { 
        float damage = Random.Range(minDamage, maxDamage); 
        toHit.TakeDamage(damage);
    }
    
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
