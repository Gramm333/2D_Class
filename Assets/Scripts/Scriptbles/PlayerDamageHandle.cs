using System.Collections;
using UnityEngine;

public class PlayerDamageHandle : MonoBehaviour
{
    public PlayerStats playerData;

    public float playerHP;
    public bool canTakeDamage = true;

    [Header("VFX")]
    public GameObject hitVFX;
    public GameObject deathVFX;
    void Start()
    {
        playerHP = playerData.HP;
    }

    public void TakeDamage(float damage, Vector2 hitPos)
    {
        if (!canTakeDamage)
            return;

        playerHP -= damage;

        // Instantiate hit VFX at projectile impact position.
        if (hitVFX != null)
        {
            Instantiate(hitVFX, hitPos, Quaternion.identity);
        }

        StartCoroutine(DealDamage());

        if (playerHP <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (deathVFX != null)
        {
            Instantiate(
                deathVFX,
                transform.position,
                Quaternion.identity
            );
            Destroy(gameObject, 0.2f);
            //enter End Game Scene
        }

        Debug.Log("Player Dead");
    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        if (trigger.CompareTag("Mob_Missile"))
        {
            ProjectileMain bulletData = trigger.GetComponent<ProjectileMain>();

            if (bulletData != null)
            {
                Vector2 hitPos = GetComponent<Collider2D>().ClosestPoint(
                    trigger.bounds.center
                );

                TakeDamage(bulletData.curDmg, hitPos);

                Destroy(trigger.gameObject);
            }
        }
    }

    public IEnumerator DealDamage()
    {
        canTakeDamage = false;

        yield return new WaitForSeconds(0.2f);

        canTakeDamage = true;
    }

}