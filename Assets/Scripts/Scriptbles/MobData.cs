using UnityEngine;

public enum MobClass
{
    Scout,
    Fighter,
    Destroyer
}

[CreateAssetMenu(fileName = "MobData", menuName = "Space Shooter/Mob Data")]
public class MobData : ScriptableObject
{
    public MobClass mobClass;

    [Header("Mob Stats")]
    public float mobHP;
    public float mobSpeed;
    public float mobDeathTimer;
    public float ScoreValue;
}