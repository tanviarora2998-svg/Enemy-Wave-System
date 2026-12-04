using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    private Animator animator;
    public bool isDied = false;
    public Image healthBar;
    public float maxHealth;
    private float currentHealth;
    public EnemyState enemyState = EnemyState.Patrol;
    EnemyDetectTarget enemyTarget;
    EnemyChasing EnemyChasing;
    EnemyShooting enemyShooting;
    public EnemyType enemyType;
    private bool deathAnimPlayed=false;
    public PatrolMovement patrolMovement;
    //EnemyWaveSystem enemyWave;

    [Header("Shooting")]
    [Tooltip("Enemy stops and shoots when the target is closer than this.")]
    public float shootRange = 5f;

    [Header("Patrol enemy chase limits")]
    [Tooltip("Max distance from the spot where the chase started. Beyond this the enemy gives up and walks back.")]
    public float maxChaseDistance = 8f;
    [Tooltip("Max seconds to chase/shoot before giving up. 0 = no time limit.")]
    public float maxChaseDuration = 0f;

    private Vector2 chaseOrigin;
    private float chaseTimer;

    void Awake()
    {
        animator = GetComponent<Animator>();
        enemyTarget = GetComponent<EnemyDetectTarget>();
        EnemyChasing = GetComponent<EnemyChasing>();
        enemyShooting = GetComponent<EnemyShooting>();
        patrolMovement = GetComponentInParent<PatrolMovement>();
        // enemyWave = GetComponentInParent<EnemyWaveSystem>();
    }
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();

        // Starting state depends on the enemy type.
        enemyState = (enemyType == EnemyType.PatrolEnemy) ? EnemyState.Patrol : EnemyState.idle;
    }

    /// <summary>True for enemies that chase on a leash and then return to patrol.</summary>
    private bool IsPatrolEnemy => enemyType == EnemyType.PatrolEnemy && patrolMovement != null;

    /// <summary>EnemyDetectTarget asks this before dropping the target when the player leaves the trigger.</summary>
    public bool KeepsTargetOutsideTrigger =>
        IsPatrolEnemy && (enemyState == EnemyState.chasing || enemyState == EnemyState.shooting);

    private void Update()
    {
        if (!isDied && KeepsTargetOutsideTrigger)
        {
            chaseTimer += Time.deltaTime;
            if (ChaseLimitReached())
                BeginReturn();
        }

        switch(enemyState)
        {
            case EnemyState.idle:
                Idle();
                break;
            case EnemyState.chasing:
                Chase();
                break;
            case EnemyState.shooting:
                Shoot();
                break;
            case EnemyState.Patrol:
                Patrol();
                break;
            case EnemyState.returning:
                ReturnToOrigin();
                break;
            case EnemyState.die:
                //if(!isDied)
                Die();
                break;
        }
    }
    public void CallUpdateState(EnemyState enemyNewState)
    {
        if(enemyState==enemyNewState) 
        return;

        enemyState = enemyNewState;

    }

    /// <summary>Called by EnemyDetectTarget while the player is inside the detection trigger.</summary>
    public void OnTargetDetected()
    {
        if (isDied) 
        return;

        // Only react when not already busy (chasing / shooting / returning / dead).
        if (enemyState != EnemyState.idle && enemyState != EnemyState.Patrol) 
        return;

        if (enemyType == EnemyType.PatrolEnemy)
        {
            if (enemyState != EnemyState.Patrol) return;

            // Remember where the chase started so we can walk back to it.
            chaseOrigin = transform.position;
            chaseTimer = 0f;
            CallUpdateState(EnemyState.chasing);
        }
        else if (enemyType == EnemyType.ChasingEnemy)
        {
            CallUpdateState(EnemyState.chasing);
        }
    }

    private bool ChaseLimitReached()
    {
        if (maxChaseDuration > 0f && chaseTimer >= maxChaseDuration)
            return true;

        float distanceFromOrigin = Vector2.Distance(transform.position, chaseOrigin);
        return distanceFromOrigin >= maxChaseDistance;
    }

    private void BeginReturn()
    {
        EnemyChasing.StopMovement();
        enemyTarget.target = null;
        CallUpdateState(EnemyState.returning);
    }

    void Patrol()
    {
        if (patrolMovement == null)
        {
            Debug.LogError("Patrol state requires a PatrolMovement component on this enemy or one of its parents.", this);
            enemyState = EnemyState.idle;
            return;
        }

        patrolMovement.PatrolMove();
    }

    void ReturnToOrigin()
    {
        if (patrolMovement.MoveTo(chaseOrigin))
            CallUpdateState(EnemyState.Patrol);   // back home, resume patrolling
    }

    void Idle()
    {
        if(enemyTarget.target != null && enemyType==EnemyType.ChasingEnemy)
        {
            CallUpdateState(EnemyState.chasing);
        }
        EnemyChasing.StopMovement();

    }
    void Chase()
    {
        if(enemyTarget.target == null)
        {
            if (IsPatrolEnemy) BeginReturn();
            else enemyState = EnemyState.idle;
            return;
        }
        EnemyChasing.MoveToTarget(enemyTarget.target.transform.position);
        float distance = Vector2.Distance(transform.position, enemyTarget.target.transform.position);
        if(distance <= shootRange)
        {
            EnemyChasing.StopMovement();
            CallUpdateState(EnemyState.shooting);
        }
    }
    void Shoot()
    {
        if (enemyTarget.target == null)
        {
            EnemyChasing.StopMovement();
            if (IsPatrolEnemy) BeginReturn();
            else CallUpdateState(EnemyState.idle);
            return;
        }

        // Target moved out of range: go after it again (small buffer avoids flip-flopping).
        float distance = Vector2.Distance(transform.position, enemyTarget.target.transform.position);
        if (distance > shootRange + 0.5f)
        {
            CallUpdateState(EnemyState.chasing);
            return;
        }

        enemyShooting.Shoot();
        EnemyChasing.StopMovement();
    }
    public void OnHit()
    {
        if (isDied)
        {
           return;
        }
        currentHealth -=50;
        //Debug.Log($"EnemyHit: {gameObject.name}", gameObject);
        UpdateHealthBar();
        if (currentHealth <=0)
        {
            isDied=true;
            enemyState = EnemyState.die;
            EnemyWaveSystem.Instance.KillEnemy();
            Destroy(gameObject, 0.5f);
        }

    }
    void Die()
    {
        if(deathAnimPlayed) return;

        deathAnimPlayed = true;
        EnemyChasing.StopMovement();
        animator.SetBool("IsHit", true);

    }
    void UpdateHealthBar()
    {
        // Debug.Log("updateHealthBar" + (float)currentHealth/maxHealth );
        healthBar.fillAmount = currentHealth/maxHealth;
    }
    public enum EnemyState
    {
        idle,
        chasing,
        Patrol,
        shooting,
        die,
        returning   // appended last so existing serialized values stay valid
    }
}
public enum EnemyType
{
    IdleEnemy,
    PatrolEnemy,
    ChasingEnemy,
}
