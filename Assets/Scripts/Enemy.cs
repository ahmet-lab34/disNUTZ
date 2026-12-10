using UnityEngine;

// DECREASES the protected value: a red cube that chases the player and hurts them on touch.
public class Enemy : MonoBehaviour
{
    // Values set in the Inspector
    [SerializeField] private string enemyName = "Red Cube";
    [SerializeField] private int damage = 10;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float attackDelay = 1f;
    [SerializeField] private float chaseRange = 8f;
    [SerializeField] private float stopDistance = 1f;
    [SerializeField] private PlayerHealth target;

    // Private state
    private EnemyType type;
    private bool touchingPlayer;
    private float nextAttackTime;

    private void Start()
    {
        // Create an object from the data class
        type = new EnemyType(enemyName, damage, speed, attackDelay);
        touchingPlayer = false;
        nextAttackTime = 0f;
        Debug.Log("Enemy spawned: " + type.Describe());
    }

    private void Update()
    {
        if (target == null || !target.IsAlive)
        {
            return;
        }

        ChaseTarget();

        if (touchingPlayer && Time.time >= nextAttackTime)
        {
            target.TakeDamage(type.Damage);
            nextAttackTime = Time.time + type.AttackDelay;
        }
    }

    private void ChaseTarget()
    {
        Vector3 goal = target.transform.position;
        goal.y = transform.position.y; // stay on the ground

        float distance = Vector3.Distance(transform.position, goal);
        if (distance > chaseRange || distance <= stopDistance)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, goal, type.Speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerHealth>() == target)
        {
            touchingPlayer = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerHealth>() == target)
        {
            touchingPlayer = false;
        }
    }
}
