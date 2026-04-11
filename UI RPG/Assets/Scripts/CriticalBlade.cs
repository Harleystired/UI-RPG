using UnityEngine;

public class CriticalBlade : Blade
{
    
    [SerializeField] private float critiChance = 0.25f;
    [SerializeField] private float critMultiplier = 2f;
    
    public override float GetDamage()
    {
        float damage = base.GetDamage();
        if (Random.value < critiChance)
        {
            Debug.Log("Critical hit");
            damage *= critMultiplier;
        }
        return damage;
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
