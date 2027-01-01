using UnityEngine;

public class ProjectileMain : MonoBehaviour
{
    public ProjectileData projectileData;

    public float curDmg;
    public float moveSpeed;

    public GameObject hitFX;

    void Start()
    {
        curDmg = Random.Range(projectileData.minDmg, projectileData.maxDmg);
        moveSpeed = projectileData.moveSpeed;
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
        if (collision.gameObject.CompareTag("Mob"))
        {
            Instantiate(hitFX, transform.position, Quaternion.identity);

            Destroy(gameObject, 1f);
        }
    }

}