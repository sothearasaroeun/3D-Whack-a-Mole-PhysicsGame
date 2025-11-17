using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private int damage = 25;

    void Start()
    {
        Destroy(gameObject, lifetime); // Auto destroy bullet
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wall"))
        {
            BreakableWall wall = other.GetComponent<BreakableWall>();
            if (wall != null)
                wall.TakeDamage(damage);

            Destroy(gameObject); // Destroy bullet on hit
        }
    }
}
