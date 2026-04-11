using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Enemy enemy;

    [SerializeField] private TMP_Text playerName, playerHealth, enemyName, enemyHealth;

    [SerializeField] private GameObject gameOverPanel;
    
    [SerializeField] private TMP_Text weapenText;
    
    [SerializeField] private Image enemyImage;

    [SerializeField] private Enemy[] enemyTypes;
    
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text killText;
    
    private int level = 1;
    private int kills = 0;
    private int killsToLevelUp = 3;
    
    private bool isGameOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       UpdateUI();
    }

    public void UpdateUI()
    {
        playerName.text = player.CharName;
        enemyName.text = enemy.CharName;
        playerHealth.text ="Health: "+ player.health.ToString("F1");
        enemyHealth.text ="Health: "+ enemy.health.ToString("F1");
        weapenText.text = "Weapon: " + player.GetWeapenName();
        enemyImage.sprite = enemy.GetSprite();
        levelText.text = "Level: " + level;
        killText.text = "Kills: " + kills + " / " + killsToLevelUp;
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
        
        PoisonZombie poisonZombie = enemy as PoisonZombie;
        if (poisonZombie != null)
        {
            Debug.Log("Player is poisoned!");
            poisonZombie.ApplyPoison(player);
        }

        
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

        kills++;

        if (kills >= killsToLevelUp)
        {
            LevelUp();
        }

        int index = Random.Range(0, enemyTypes.Length);

        enemy = enemyTypes[index];

        enemy.ResetEnemy();

        UpdateUI();
    }
    
    private void LevelUp()
    {
        level++;
        kills = 0;
        killsToLevelUp += 2;

        player.health = player.maxHealth;

        Debug.Log("LEVEL UP! Now level " + level);
    }

    public void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over");
        
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        
        SceneManager.LoadScene(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
