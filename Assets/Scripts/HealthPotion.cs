using UnityEngine;

// INCREASES the protected value: a green pickup that heals the player.
public class HealthPotion : MonoBehaviour
{
    // Values set in the Inspector
    [SerializeField] private int healAmount = 25;
    [SerializeField] private float spinSpeed = 90f;

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player == null || !player.IsAlive)
        {
            return;
        }

        // Keep the potion for later if the player is already at full health
        if (player.IsFull)
        {
            Debug.Log("Health is already full. The potion stays here.");
            return;
        }

        player.Heal(healAmount);
        Destroy(gameObject);
    }
}
