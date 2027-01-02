using UnityEngine;

public class ProjectileMain : MonoBehaviour
{
    public ProjectileData projectileData;

    public float curDmg;
    public float moveSpeed;

    public GameObject hitFX;
    public float lifeTime = 3f;

    private bool hasHit;

    void Start()
    {
        curDmg = Random.Range(projectileData.minDmg, projectileData.maxDmg);
        curDmg = Mathf.Round(curDmg);

        moveSpeed = projectileData.moveSpeed;

        lifeTime = projectileData.lifeTime;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        ProjectileMove();
    }

    public void ProjectileMove()
    {
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckProjectileHit(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckProjectileHit(other.gameObject);
    }

    private void CheckProjectileHit(GameObject target)
    {
        if (hasHit)
            return;

        bool validTarget = false;

        switch (projectileData.projectileType)
        {
            case ProjectileType.Friendly:
                validTarget = target.CompareTag("Mob");
                break;

            case ProjectileType.Enemy:
                validTarget = target.CompareTag("Player");
                break;
        }

        if (!validTarget)
            return;

        hasHit = true;

        if (hitFX != null)
        {
            Instantiate(hitFX, transform.position, Quaternion.identity);
        }

        Destroy(gameObject, 1f);
    }

}