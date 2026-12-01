using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCapsuleController : MonoBehaviour
{
    [SerializeField] private float speed = 3.0f;
    [SerializeField] private float rotationSpeed = 100.0f;
    [SerializeField] private float knockbackStrength = 10f;
    private InputSystem_Actions controls;
    private Rigidbody playerRb;

    [SerializeField] private GameManager gameManager;

    private bool hasPowerup = false;
    [SerializeField] private float powerupDuration = 7f;
    [SerializeField] private float powerupMultiplier = 25.0f;
    [SerializeField] private GameObject powerupIndicator;

    [SerializeField] private GameObject projectileSpawnPos;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileFireRate;
    private bool canFireProjectile = true;

    // Awake is called once when the script instance is being loaded
    void Awake()
    {
        controls = new InputSystem_Actions();
        playerRb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    void Update()
    {

        if (canFireProjectile)
        {
            if (controls.Player.Attack.triggered)
            {
                GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPos.transform.position, playerRb.transform.rotation);
                Rigidbody projectileRb = projectile.GetComponent<Rigidbody>();
                projectileRb.AddForce(playerRb.transform.forward * 10f, ForceMode.Impulse);
                canFireProjectile = false;
                StartCoroutine(ProjectileCooldown());
            }
        }

        // Update the powerup indicator position
        if (powerupIndicator != null)
        {
            powerupIndicator.transform.position = transform.position + new Vector3(0, 0.5f, 0);
        }

        if (transform.position.y < -5)
        {
            gameManager.GameOver();
            Destroy(playerRb);
        }
        // Read the Move action
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardInput = moveInput.y;
        float rotateInput = moveInput.x;
        // Calculate movement direction based on input
        Vector3 moveDirection = new Vector3(0, 0, forwardInput).normalized;
        Vector3 rotation = new Vector3(0, rotateInput, 0);
        // Move the player capsule
        playerRb.transform.Translate(speed * Time.deltaTime * moveDirection);
        // Rotate the player capsule
        playerRb.transform.Rotate(rotationSpeed * Time.deltaTime * rotation);
    }

    

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = collision.gameObject.transform.position - transform.position;
            enemyRb.AddForce(knockbackStrength * powerupMultiplier * awayFromPlayer, ForceMode.Impulse);
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = collision.gameObject.transform.position - transform.position;
            enemyRb.AddForce(awayFromPlayer * knockbackStrength, ForceMode.Impulse);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            hasPowerup = true;
            Destroy(other.gameObject);
            powerupIndicator.SetActive(true);
            StartCoroutine(PowerupCountdownRoutine());
        }
    }

    private IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(powerupDuration);
        hasPowerup = false;
        powerupIndicator.SetActive(false);
    }

    private IEnumerator ProjectileCooldown()
    {
        yield return new WaitForSeconds(projectileFireRate);
        canFireProjectile = true;
    }
}


