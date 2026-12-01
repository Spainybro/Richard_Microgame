using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3.0f;
    [SerializeField] private float mass = 1.0f;
    private Rigidbody enemyRb;
    private GameObject player;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        enemyRb.mass = mass;
        player = GameObject.Find("Player");
    }

    void Update()
    {
        Vector3 direction = (player.transform.position - transform.position).normalized;
        direction.y = 0; // keep them on the ground
        transform.Translate(speed * Time.deltaTime * direction);

        transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));

        if (transform.position.y < -5)
        {
            Destroyed();
        }
    }

    public void Destroyed() => Destroy(gameObject);
}
