using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;

    bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

   public void TakeDamage(int amount)
   {
       
         if (currentHealth <= 0 && !isDead)
         {
              isDead = true;
              Die();
         }
        else if (currentHealth > 0) 
        {
            currentHealth -= amount;
            Debug.Log(gameObject.name + " took damage. Current health: " + currentHealth);
        }
    }    

    void Die()
    {
        // Implement death behavior here (e.g., play animation, disable character, etc.)
        Debug.Log(gameObject.name + " has died.");
    }
}
