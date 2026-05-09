using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    public float health = 100f;
    public GameObject vfx; 
    public float detectionRadius = 10f;
    public float attackRadius = 2f;
    public float moveSpeed = 3f;
    public Transform player;
    public Animator animator; 
    public NavMeshAgent navMeshAgent; 

    private bool isAttacking = false; 

    public float atkValue = 10;

    private float maxHp;
    public Image hpImg;


    void Start()
    {
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        if (navMeshAgent == null)
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
        }
        navMeshAgent.speed = moveSpeed;
        navMeshAgent.stoppingDistance = 1;

        maxHp = health;
    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRadius && !isAttacking)
        {
           
            ChasePlayer();
        }
        else if (distanceToPlayer > detectionRadius)
        {
          
            animator.SetBool("IsMove", false);
            navMeshAgent.isStopped = true;
        }

        if (distanceToPlayer <= attackRadius && !isAttacking)
        {
            AttackPlayer();
        }
    }

    void ChasePlayer()
    {

        animator.SetBool("IsMove", true);
        navMeshAgent.isStopped = false;
        navMeshAgent.SetDestination(player.position);  
    }

    void AttackPlayer()
    {
        animator.SetTrigger("ATK");
        isAttacking = true;
    }

    public void TakeDamage(float damage)
    {
        Instantiate(vfx, transform.position, Quaternion.identity);
        health -= damage;
        hpImg.fillAmount = health / maxHp;
        if (health <= 0f)
        {
            Die(); 
        }
    }

    void Die()
    {
        player.GetComponent<PlayerController>().Die();
        int ran = Random.Range(0, 5);
        if (ran == 1)
        {
            GameObject go = Resources.Load<GameObject>("HP");
            Instantiate(go, transform.position, Quaternion.identity);
        }
        else if (ran == 2)
        {
            GameObject go = Resources.Load<GameObject>("Weapon");
            Instantiate(go, transform.position, Quaternion.identity);
        }
        else if (ran == 3)
        {
            GameObject go = Resources.Load<GameObject>("Grenade");
            Instantiate(go, transform.position, Quaternion.identity);
        }
        else if (ran == 4)
        {
            GameObject go = Resources.Load<GameObject>("Pills");
            GameObject goes
                 =Instantiate(go, transform.position + new Vector3(0,0.5f,0), Quaternion.identity);
            goes.transform.localScale = Vector3.one * 3f;
        }

        Destroy(gameObject); 
    }

    public void OnAttackEvent()
    {
        player.GetComponent<PlayerController>().TakeDamage(atkValue);

    }

    public void EndAttack()
    {
        isAttacking = false;
    }

   
}