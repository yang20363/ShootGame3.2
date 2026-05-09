using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 20f;  

    private void Start()
    {
        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
         
            Enemy enemy = other.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);  
            }

            Destroy(gameObject);  
        }
    }
}