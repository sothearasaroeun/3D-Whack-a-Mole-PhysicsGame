using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private Camera playerCamera; // Assign your camera in inspector
    [SerializeField] private float maxShootDistance = 100f; // How far the bullet can go

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left click
        {
            ShootTowardsMouse();
        }
    }

    void ShootTowardsMouse()
    {
        // Create a ray from the camera through the mouse position
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit, maxShootDistance))
        {
            targetPoint = hit.point; // If we hit something, shoot there
        }
        else
        {
            // Otherwise, shoot far in the direction of the ray
            targetPoint = ray.origin + ray.direction * maxShootDistance;
        }

        // Instantiate bullet
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // Calculate direction
        Vector3 direction = (targetPoint - firePoint.position).normalized;

        // Apply force
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
        bulletRb.velocity = direction * bulletSpeed;

        // Optional: make bullet look at target
        bullet.transform.forward = direction;
    }
}
