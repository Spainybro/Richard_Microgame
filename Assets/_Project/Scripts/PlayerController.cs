using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 150f;
    [SerializeField] private float knockbackStrength = 10f;
    private InputSystem_Actions controls;
    private Rigidbody playerRb;
    private GameObject focalPoint;

    [SerializeField] private GameManager gameManager;

    private bool hasPowerup = false;
    [SerializeField] private float powerupDuration = 7f;
    [SerializeField] private float powerupMultiplier = 25.0f;
    [SerializeField] private GameObject powerupIndicator;

    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileFireRate;
    private bool canFireProjectile = true;

    private void Awake()
    {
        controls = new InputSystem_Actions();
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // Read the Move action
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardInput = moveInput.y;
        playerRb.AddForce(forwardInput * playerSpeed * Time.deltaTime * focalPoint.transform.forward);

        if (canFireProjectile)
        {
            if (controls.Player.Attack.triggered)
            {
                GameObject projectile = Instantiate(projectilePrefab, transform.position + focalPoint.transform.forward, focalPoint.transform.rotation);
                Rigidbody projectileRb = projectile.GetComponent<Rigidbody>();
                projectileRb.AddForce(focalPoint.transform.forward * 10f, ForceMode.Impulse);
                canFireProjectile = false;
                StartCoroutine(ProjectileCooldown());
            }
        }

        // Update the powerup indicator position
        if (powerupIndicator != null)
        {
            powerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);
        }

        if (transform.position.y < -10)
        {
            gameManager.GameOver();
            StartCoroutine(PlayerGameOver());
        }
    }

    public void PlayerUpdate(GameObject player)
    {

        playerRb = player.GetComponent<Rigidbody>();

    }

    private IEnumerator PlayerGameOver()
    {
        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = collision.gameObject.transform.position - transform.position;
            enemyRb.AddForce(knockbackStrength * powerupMultiplier * awayFromPlayer, ForceMode.Impulse);
        }else if (collision.gameObject.CompareTag("Enemy"))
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