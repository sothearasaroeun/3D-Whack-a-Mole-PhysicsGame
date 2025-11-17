using UnityEngine;

public class ZombieAutoWalk : MonoBehaviour
{
    [Header("Target")]
    public Transform player; // Assign the player here

    [Header("Movement Settings")]
    public float moveSpeed = 2f;       // Walking speed
    public float rotationSpeed = 5f;   // Turning speed
    public float stopDistance = 1.5f;  // How close to get to the player

    [Header("Death Settings")]
    public GameObject deathEffect; // Optional: particle effect prefab

    private bool isDead = false;

    void Update()
    {
        if (player == null || isDead) return;

        // Calculate direction to player (horizontal only)
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        // Rotate smoothly toward the player
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Move toward player automatically if farther than stopDistance
        if (distance > stopDistance)
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
    }

    // Detect collision with bullets
    private void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Bullet"))
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        // Optional: spawn death effect
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        // Destroy the zombie
        Destroy(gameObject);
    }
}
