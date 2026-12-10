using UnityEngine;

// PROTECTED VALUE: the player's health, always kept between 0 and maxHealth.
[RequireComponent(typeof(PlayerMovement))]
public class PlayerHealth : MonoBehaviour
{
    // Values set in the Inspector
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int startHealth = 100;

    // Private state
    private int health;
    private PlayerMovement movement;

    // Property with a guard: never below 0, never above maxHealth
    public int Health
    {
        get { return health; }
        private set
        {
            if (value < 0)
            {
                value = 0;
            }
            if (value > maxHealth)
            {
                value = maxHealth;
            }
            health = value;
        }
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    // Calculated properties (get only)
    public bool IsAlive
    {
        get { return health > 0; }
    }

    public bool IsFull
    {
        get { return health >= maxHealth; }
    }

    private void Start()
    {
        movement = GetComponent<PlayerMovement>();
        Health = startHealth; // goes through the guard too
        Debug.Log(movement.PlayerName + " starts with " + Health + "/" + maxHealth + " health.");
    }

    // Called by things that hurt the player (Enemy)
    public void TakeDamage(int amount)
    {
        if (!IsAlive || amount <= 0)
        {
            return;
        }

        Health = Health - amount;
        Debug.Log(movement.PlayerName + " took " + amount + " damage. Health: " + Health + "/" + maxHealth);

        if (!IsAlive)
        {
            Die();
        }
    }

    // Called by things that heal the player (HealthPotion)
    public void Heal(int amount)
    {
        if (!IsAlive || amount <= 0)
        {
            return;
        }

        Health = Health + amount;
        Debug.Log(movement.PlayerName + " healed " + amount + ". Health: " + Health + "/" + maxHealth);
    }

    private void Die()
    {
        movement.CanMove = false;
        Debug.Log("GAME OVER: " + movement.PlayerName + " has no health left.");
    }
}
