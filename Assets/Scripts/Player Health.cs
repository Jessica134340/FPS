using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float health = 100f;
    public float maxHealth;
    public Image healthBar;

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

    }

}