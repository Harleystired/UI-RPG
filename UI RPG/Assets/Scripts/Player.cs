using UnityEngine;
using UnityEngine.TextCore.Text;

public class Player : Characters
{

    [SerializeField] private Weapen activeWeapen;
    public override void Attack(Characters enemyToHit)
    {
        enemyToHit.TakeDamage(activeWeapen);
        //float damage = activeWeapen.GetDamage();
        //enemyToHit.TakeDamage(damage);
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
