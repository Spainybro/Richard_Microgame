using System.Collections;
using UnityEngine;

public class ProjectileMove : MonoBehaviour
{
    [SerializeField] private float speed = 20.0f;
    [SerializeField] private float lifetime = 5.0f;
    [SerializeField] private float knockbackForce = 20.0f;
    [SerializeField] private float bound = 20.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(DestroyAfterLifetime());
    }

    // Update is called once per frame
    void Update()
    {

        transform.Translate(speed * Time.deltaTime * Vector3.forward);

        if (transform.position.z > bound || transform.position.z < -bound)
        {
            Destroy(gameObject);
        }
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
            if (enemyRb != null)
            {
                Vector3 knockbackDirection = (collision.transform.position - transform.position).normalized;
                enemyRb.AddForce(knockbackDirection * knockbackForce, ForceMode.Impulse);
            }
            Destroy(gameObject);
        }
    }

    private IEnumerator DestroyAfterLifetime()
    {
        yield return new WaitForSeconds(lifetime);
        Destroy(gameObject);
    }
}
