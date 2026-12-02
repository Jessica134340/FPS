using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float health = 100f;
    public float maxHealth;
    public Image healthBar;

    private bool isDead;

    public GameManager gameManager;
    public void TakeDamage(float damage)
    {
        health -= damage;

        if(health <= damage)
        {
            print("Player died!");
        }

    }    

    void Start()
    {
        maxHealth = health;

    }

    void Update()
    {

        healthBar.fillAmount = Mathf.Clamp(health / maxHealth, 0, 1);

        if(health <= 0 && !isDead)
        {
            isDead = true;

            gameManager.gameOver();

            Debug.Log("Dead");
        }

    }

}