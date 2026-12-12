using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    private float powerupInverseElapsedTime;
    [SerializeField] private TextMeshProUGUI powerUpTimeText;
    [SerializeField] private Selectable powerUpSlider;

    [SerializeField] private GameObject projectileSpawnPos;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileFireRate;
    private bool canFireProjectile = true;

    // Awake is called once when the script instance is being loaded
    void Awake()
    {
        gameObject.SetActive(true);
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
            powerupIndicator.transform.position = transform.position + new Vector3(0, 2f, 0);
        }

        if (transform.position.y < -5)
        {
            gameManager.GameOver();
            controls.Player.Disable();
            gameObject.SetActive(false);
        }
        // Read the Move action
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardInput = moveInput.y;
        float rotateInput = moveInput.x;
        // Calculate movement direction based on input
        Vector3 moveDirection = new Vector3(0, 0, forwardInput).normalized;
        Vector3 rotation = new(0, rotateInput, 0);
        if (playerRb != null)
        {
            // Apply movement and rotation to the player capsule
            // Move the player capsule
            playerRb.transform.Translate(speed * Time.deltaTime * moveDirection);
            // Rotate the player capsule
            playerRb.transform.Rotate(rotationSpeed * Time.deltaTime * rotation);
        }
        
        if(hasPowerup)
        {
            powerupInverseElapsedTime -= Time.deltaTime;
            powerUpSlider.GetComponent<Slider>().value = powerupInverseElapsedTime / powerupDuration;
        }
    }

    

    private void OnCollisionEnter(Collision collision)
    {
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            StartCoroutine(enemy.KnockedBack(knockbackStrength * powerupMultiplier, transform.forward));
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            StartCoroutine(enemy.KnockedBack(knockbackStrength, transform.forward));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            hasPowerup = true;
            powerupInverseElapsedTime = powerupDuration;
            powerUpTimeText.gameObject.SetActive(true);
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
        powerUpTimeText.gameObject.SetActive(false);
    }




    private IEnumerator ProjectileCooldown()
    {
        yield return new WaitForSeconds(projectileFireRate);
        canFireProjectile = true;
    }



}


