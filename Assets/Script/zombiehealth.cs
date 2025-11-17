using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    [SerializeField] private int maxHealth = 50;
    private int currentHealth;

    [Header("Shrink Settings")]
    public float shrinkAmount = 0.1f;
    public float minScaleBeforeBreak = 0.3f;
    public float shrinkDuration = 0.15f; // smooth shrink time

    [Header("Optional Effects")]
    public GameObject destroyEffect;

    private Rigidbody[] pieces;
    private bool isShrinking = false;

    void Start()
    {
        currentHealth = maxHealth;
        pieces = GetComponentsInChildren<Rigidbody>();

        foreach (var piece in pieces)
            piece.isKinematic = true;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // Start smooth shrink
        if (!isShrinking)
            StartCoroutine(SmoothShrink());

        // Break if health hit zero
        if (currentHealth <= 0)
            BreakWall();
    }

    private System.Collections.IEnumerator SmoothShrink()
    {
        isShrinking = true;

        Vector3 startScale = transform.localScale;
        Vector3 targetScale = startScale - Vector3.one * shrinkAmount;

        // Prevent negative scale
        targetScale = new Vector3(
            Mathf.Max(targetScale.x, 0.1f),
            Mathf.Max(targetScale.y, 0.1f),
            Mathf.Max(targetScale.z, 0.1f)
        );

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / shrinkDuration;
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }

        isShrinking = false;

        // Check size threshold
        if (transform.localScale.x <= minScaleBeforeBreak)
            BreakWall();
    }

    private void BreakWall()
    {
        if (destroyEffect != null)
            Instantiate(destroyEffect, transform.position, Quaternion.identity);

        foreach (var piece in pieces)
        {
            piece.isKinematic = false;
            piece.AddExplosionForce(200f, transform.position, 5f);
        }

        Destroy(gameObject, 5f);
    }
}
