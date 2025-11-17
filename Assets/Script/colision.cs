using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private float knockbackForce = 10f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Zombie"))
        {
            Vector3 knockback = (transform.position - collision.transform.position).normalized * knockbackForce;
            rb.AddForce(knockback, ForceMode.Impulse);
        }
    }
}
