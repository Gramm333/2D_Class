using UnityEngine;

public class MobMainScript : MonoBehaviour
{
    [Header("Mob Data")]
    public MobData mobData;

    public MobClass mobClass;
    public float mobHP;
    public float mobSpeed;
    public float ScoreValue;

    [Header("Components")]
    public Rigidbody2D rb;
    public Transform curTarget;

    [Header("Patrol")]
    public Transform patrolCheck01;
    public Transform patrolCheck02;
    public Transform curPatrolCheck;

    [Header("Attack")]
    public GameObject mobMissilePrefab;
    public Transform missileSpawnPos;

    public float attackRange;
    public float attackCoolDown;
    public float attackTimer;

    [Header("VFX")]
    public GameObject hitVFX;
    public GameObject deathVFX;

    public enum MobState
    {
        Patrol,
        Chase,
        Attack,
        GetHit
    }

    public MobState mobState;

    private MobState previousState;

    private bool isDead;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Initiate();
    }

    private void Initiate()
    {
        mobClass = mobData.mobClass;
        mobHP = mobData.mobHP;
        mobSpeed = mobData.mobSpeed;
        ScoreValue = mobData.ScoreValue;
        curPatrolCheck = patrolCheck01;

        mobState = MobState.Patrol;

        attackTimer = 0;
    }

    void Update()
    {
        if (isDead)
            return;

        MobCoolDown();

        HandleMobState();
    }
    public void RotateMob(Vector2 direction)
    {
        if (direction == Vector2.zero)
            return;

        Quaternion rotation = Quaternion.FromToRotation(
            Vector3.down,
            direction
        );

        rb.MoveRotation(rotation.eulerAngles.z);
    }

    public void MobCoolDown()
    {
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }
    }

    public void HandleMobState()
    {
        switch (mobState)
        {
            case MobState.Patrol:
                Patrol();
                break;

            case MobState.Chase:
                Chase();
                break;

            case MobState.Attack:
                Attack();
                break;

            case MobState.GetHit:
                GetHit();
                break;
        }
    }

    public void ChangeState(MobState newState)
    {
        if (mobState == newState)
            return;

        mobState = newState;
    }

    public void Patrol()
    {
        if (curTarget != null)
        {
            ChangeState(MobState.Chase);
            return;
        }

        Vector2 targetPos = curPatrolCheck.position;

        Vector2 direction = targetPos - rb.position;
        RotateMob(direction);

        rb.MovePosition(Vector2.MoveTowards(
            rb.position,
            targetPos,
            mobSpeed * Time.deltaTime
        ));

        float distance = Vector2.Distance(rb.position, targetPos);

        if (distance <= 0.1f)
        {
            if (curPatrolCheck == patrolCheck01)
            {
                curPatrolCheck = patrolCheck02;
            }
            else
            {
                curPatrolCheck = patrolCheck01;
            }
        }
    }

    public void Chase()
    {
        if (curTarget == null)
        {
            ChangeState(MobState.Patrol);
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            curTarget.position
        );

        if (distance <= attackRange)
        {
            ChangeState(MobState.Attack);
            return;
        }

        Vector2 direction = curTarget.position - transform.position;
        RotateMob(direction);

        rb.MovePosition(Vector2.MoveTowards(
            rb.position,
            curTarget.position,
            mobSpeed * Time.deltaTime
        ));
    }

    public void Attack()
    {
        if (curTarget == null)
        {
            ChangeState(MobState.Patrol);
            return;
        }
        Vector2 direction = curTarget.position - transform.position;

        RotateMob(direction);

        float distance = Vector2.Distance(
            transform.position,
            curTarget.position
        );

        if (distance > attackRange)
        {
            ChangeState(MobState.Chase);
            return;
        }

        if (attackTimer <= 0)
        {
            Shoot();

            attackTimer = attackCoolDown;
        }
    }

    public void Shoot()
    {
        Vector2 direction = curTarget.position - missileSpawnPos.position;

        Quaternion rotation = Quaternion.FromToRotation(
            Vector3.up,
            direction
        );

        Instantiate(
            mobMissilePrefab,
            missileSpawnPos.position,
            rotation
        );
    }

    public void GetHit()
    {
        ChangeState(previousState);
    }

    public void TakeDamage(float damage, Vector2 hitPos)
    {
        if (isDead)
            return;

        mobHP -= damage;

        if (hitVFX != null)
        {
            Instantiate(hitVFX, hitPos, Quaternion.identity);
        }

        if (mobHP <= 0)
        {
            Die();
            return;
        }

        previousState = mobState;

        ChangeState(MobState.GetHit);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Detect player.
        if (other.CompareTag("Player"))
        {
            curTarget = other.transform;

            if (mobState == MobState.Patrol)
            {
                ChangeState(MobState.Chase);
            }
        }

        // Receive projectile damage.
        if (other.CompareTag("Player_Missile"))
        {
            ProjectileMain shot = other.GetComponent<ProjectileMain>();

            if (shot != null)
            {
                Vector2 hitPos = other.ClosestPoint(transform.position);

                TakeDamage(shot.curDmg, hitPos);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Player leaves detection radius.
        if (other.CompareTag("Player"))
        {
            if (curTarget == other.transform)
            {
                curTarget = null;

                if (mobState != MobState.GetHit)
                {
                    ChangeState(MobState.Patrol);
                }
            }
        }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (deathVFX != null)
        {
            Instantiate(
                deathVFX,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject, mobData.mobDeathTimer);
    }

}