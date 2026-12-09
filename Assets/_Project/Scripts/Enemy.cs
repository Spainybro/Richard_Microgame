using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3.0f;
    [SerializeField] private float mass = 1.0f;
    private Rigidbody enemyRb;
    private GameObject player;

    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = speed;

        enemyRb = GetComponent<Rigidbody>();
        enemyRb.mass = mass;
        player = GameObject.Find("Wave_Player");
    }

    void Update()
    {       
        
        agent.SetDestination(player.transform.position);

        transform.LookAt(new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z));

        if (transform.position.y < -5||transform.position.y > 20||transform.position.z > 15||transform.position.z < -15||transform.position.x > 15||transform.position.x < -15)
        {
            Destroyed();
        }
    }

    private void Destroyed()
    {        
        Debug.Log("Enemy Destroyed");
        Destroy(gameObject,2f);
    }

    public IEnumerator KnockedBack(float forceUpperbound, Vector3 direction)
    {
        agent.enabled = false;
        enemyRb.isKinematic = false;
        float RandForce = Random.Range(10, forceUpperbound);
        enemyRb.AddForce(direction * RandForce, ForceMode.Impulse);
        yield return new WaitForSeconds(0.5f);
        enemyRb.linearVelocity = Vector3.zero;
        agent.enabled = true;
        enemyRb.isKinematic = true;
    }
}
