using UnityEngine;

public class Grenade : MonoBehaviour
{

    public float explodeDelay = 3f;       // 多少秒后爆炸
    public float explosionRadius = 5f;    // 爆炸范围半径
    public float damage = 50f;            // 爆炸伤害
    public GameObject explodeEffect;      // 爆炸特效预制体

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 延时爆炸
        Invoke(nameof(Explode), explodeDelay);
    }

    void Explode()
    {
        // 1. 生成爆炸特效
        if (explodeEffect != null)
        {
            Instantiate(explodeEffect, transform.position, Quaternion.identity);
        }

        // 2. 范围检测所有碰撞体
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);

        // 3. 遍历找到所有 Tag=Enemy 的对象
        foreach (var hit in colliders)
        {
            if (hit.CompareTag("Enemy"))
            {
                // 4. 获取敌人身上的 Enemy 脚本
                Enemy enemyScript = hit.GetComponent<Enemy>();

                if (enemyScript != null)
                {
                    // 5. 调用受伤方法 → 传入伤害
                    enemyScript.TakeDamage(damage);
                }
            }
        }

        // 6. 销毁手榴弹
        Destroy(gameObject);
    }

 
}