using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Space Shooter/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Player Health")]
    public float HP;

    [Header("Player Combat")]
    public float FireRate;

    [Header("Player Movement")]
    public float BaseMoveSpeed;
    public float BoostSpeed;

    [Header("Player Boost")]
    public float BoostCap;
}