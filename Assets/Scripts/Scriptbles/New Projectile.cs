using UnityEngine;

[CreateAssetMenu(fileName = "New Projectile", menuName = "Game/Projectile Data")]
public class ProjectileData : ScriptableObject
{
    public float minDmg;
    public float maxDmg;
    public float moveSpeed;
}