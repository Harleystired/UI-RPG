using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Enemy enemy;

    [SerializeField] private TMP_Text playerName, playerHealth, enemyName, enemyHealth;
    
    private bool isGameOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    private void UpdateUI()
    {
        playerName.text = player.CharName;
        enemyName.text = enemy.CharName;
        playerHealth.text ="Health: "+ player.health.ToString("F1");
        enemyHealth.text ="Health: "+ enemy.health.ToString("F1");
    }

    public void PlayerAttack()
    {
        if (isGameOver) return;
        player.Attack(enemy);

        if (enemy.health <= 0)
        {
            EnemyKilled();
            return;
        }
        
        enemy.Attack(player);
        
        UpdateUI();
        CheckGameOver();
    }

    private void CheckGameOver()
    {
        if (player.health <= 0)
        {
            GameOver();
        }
    }

    public void EnemyKilled()
    {
        Debug.Log("New enemy");
        enemy.health = Random.Range(10f, 30f);

        UpdateUI();
    }

    public void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over");
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
