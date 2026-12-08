using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ProjectileMove : MonoBehaviour
{
    [SerializeField] private float speed = 20.0f;
    [SerializeField] private float lifetime = 5.0f;
    [SerializeField] private float knockbackForce = 20.0f;
    [SerializeField] private float bound = 15.0f;

    private void OnEnable()
    {
        Destroy(gameObject, lifetime);
    }       

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.forward);

        if (transform.position.z > bound || 
            transform.position.z < -bound || 
            transform.position.x > bound ||
            transform.position.x < -bound)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRb = enemy.GetComponent<Rigidbody>();
            if (enemyRb != null)
            {
                StartCoroutine(enemy.knockedBack(knockbackForce, transform.forward));
            }
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Default"))
        {
            Destroy(gameObject);
        }
    }

}