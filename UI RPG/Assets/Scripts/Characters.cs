using UnityEngine;

public abstract class Characters : MonoBehaviour
{
    public float health;
    [SerializeField]
    private string charName;

    public string CharName
    {
        get { return charName; }
    }

    public abstract void Attack(Characters toHit);

    public void TakeDamage(float damage)
    {
        health = health - damage;
        Debug.Log(charName + " takes " + damage + "damage! Health: " + health);
        
    }

    public void TakeDamage(Weapen throwWeapen)
    {
        float damage = throwWeapen.GetDamage();
        TakeDamage(damage);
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
