using UnityEngine;
using TMPro; // Required for TextMeshPro

public class UIManager : MonoBehaviour
{
    [Header("References")]
    public Health playerHealth;
    public Shooting playerShooting;

    [Header("UI Elements")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI ammoText;

    void Update()
    {
        // Update Health Display
        if (playerHealth != null)
        {
            healthText.text = "HP: " + playerHealth.currentHealth;

            // Optional: Turn red if health is low
            healthText.color = playerHealth.currentHealth <= 1 ? Color.red : Color.white;
        }

        // Update Ammo Display
        if (playerShooting != null)
        {
            //ammoText.text = "ROCKETS: " + playerShooting.;
        }
    }
}