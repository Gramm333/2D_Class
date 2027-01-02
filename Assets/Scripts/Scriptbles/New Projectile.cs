using UnityEngine;

public enum ProjectileType
{
    Friendly,
    Enemy
}

[CreateAssetMenu(fileName = "New Projectile", menuName = "Game/Projectile Data")]
public class ProjectileData : ScriptableObject
{
    [Header("Projectile Type")]
    public ProjectileType projectileType;

    [Header("Projectile Stats")]
    public float minDmg;
    public float maxDmg;
    public float moveSpeed;
    public float lifeTime;

}