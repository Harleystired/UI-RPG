using UnityEngine;
using UnityEngine.TextCore.Text;

public class Player : Characters
{

    [SerializeField] private Weapen[] weapens;
    private int currentWeaponIndex = 0;
    private Weapen activeWeapen;
    public override void Attack(Characters enemyToHit)
    {
        enemyToHit.TakeDamage(activeWeapen);
        //float damage = activeWeapen.GetDamage();
        //enemyToHit.TakeDamage(damage);
    }

  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeWeapen = weapens[currentWeaponIndex];
    }

    public void NextWeapen()
    {
        currentWeaponIndex++;

        if (currentWeaponIndex >= weapens.Length)
            currentWeaponIndex = 0;

        activeWeapen = weapens[currentWeaponIndex];
        
        Debug.Log("Switched to: " + activeWeapen.weapenName);
        FindObjectOfType<GameManager>().UpdateUI();
    }

    public void PreviousWeapen()
    {
        currentWeaponIndex--;

        if (currentWeaponIndex < 0)
            currentWeaponIndex = weapens.Length - 1;

        activeWeapen = weapens[currentWeaponIndex];
        FindObjectOfType<GameManager>().UpdateUI();
    }

    public string GetWeapenName()
    {
        return activeWeapen.weapenName;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
