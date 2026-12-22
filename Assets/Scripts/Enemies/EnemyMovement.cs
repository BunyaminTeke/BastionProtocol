using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(NavMeshAgent), typeof(Health))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float attackInterval = 1f;
    private bool isAttacking;
    private float attackTimer;

    [SerializeField] private Health castleHealth;
    [SerializeField] private float attackingDamage = 10f;

    [SerializeField] private Animator animator;

    private Health health;
    private bool isDead;

    private NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
    }

    void Update()
    {
        if (isDead)
            return;

        HandleEnemyStatus();
        HandleAttacking();
    }

    void HandleEnemyStatus()
    {
        if (isAttacking)
            return;

        if (!agent.pathPending &&
            agent.pathStatus == NavMeshPathStatus.PathComplete &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            isAttacking = true;
            agent.isStopped = true;

            animator.SetBool("IsMoving", false);
            animator.SetBool("IsAttacking", true);
        }
    }

    void HandleAttacking()
    {
        if (isAttacking)
        {
            attackTimer += Time.deltaTime;

            if (attackTimer >= attackInterval)
            {
                castleHealth.TakeDamage(attackingDamage);
                attackTimer -= attackInterval;
            }
        }
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    void HandleDeath(Health deadHealth)
    {
        isDead = true;
        isAttacking = false;

        agent.isStopped = true;
        agent.enabled = false;

        GetComponent<Collider>().enabled = false;

        animator.SetBool("IsMoving", false);
        animator.SetBool("IsAttacking", false);
        animator.SetBool("IsDead", true);
    }

    public void Initialize(Transform target, Health castleHealth)
    {
        this.target = target;
        this.castleHealth = castleHealth;

        Debug.Log("Hedef konumu: " + target.position);

        agent.SetDestination(target.position);
        animator.SetBool("IsMoving", true);
    }

}