using UnityEngine;
using UnityEngine.TextCore.Text;

public class Enemy : Characters
{
    
    [SerializeField] protected float minDamage, maxDamage;

    [SerializeField] private Sprite enemySprite;
    private float startHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Sprite GetSprite()
    {
        return enemySprite;
    }
    public override void Attack(Characters toHit)
    { 
        float damage = Random.Range(minDamage, maxDamage); 
        toHit.TakeDamage(damage);
    }
    
    
    void Start()
    {

    }
    
    public void ResetEnemy()
    {
        health = maxHealth;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
