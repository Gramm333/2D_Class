using UnityEngine;

public class MobMainScript : MonoBehaviour
{
    [Header("Mob Data")]
    public MobData mobData;

    public MobClass mobClass;
    public float mobHP;
    public float mobSpeed;

    [Header("Components")]
    public Rigidbody rb;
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

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        mobClass = mobData.mobClass;
        mobHP = mobData.mobHP;
        mobSpeed = mobData.mobSpeed;

        curPatrolCheck = patrolCheck01;

        mobState = MobState.Patrol;

        attackTimer = attackCoolDown;
    }

    void Update()
    {
        HandleMobState();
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

    }

    public void Chase()
    {

    }

    public void Attack()
    {

    }

    public void GetHit()
    {

    }

    public void TakeDamage(float damage)
    {
        mobHP -= damage;

        if (hitVFX != null)
        {
            Instantiate(hitVFX, transform.position, Quaternion.identity);
        }

        if (mobHP <= 0)
        {
            Die();
        }
        else
        {
            ChangeState(MobState.GetHit);
        }
    }

    public void Die()
    {
        if (deathVFX != null)
        {
            Instantiate(deathVFX, transform.position, Quaternion.identity);
        }

        Destroy(gameObject, mobData.mobDeathTimer);
    }

}