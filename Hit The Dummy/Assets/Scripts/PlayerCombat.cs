using JetBrains.Annotations;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float comboResetTime = 1.0f;
    public float attackCooldown = 0.4f;

    private int attackCount = 0;
    private float lastAttackTime = 0f;
    private float lastAttackPerformedTime = -999f;

    public void Attack()
    {
        if (Time.time < lastAttackPerformedTime + attackCooldown)
        {
            Debug.Log("Attack on cooldown!");
            return;
        }

        lastAttackPerformedTime = Time.time;

        if (Time.time - lastAttackTime > comboResetTime)
            attackCount = 0;

        attackCount++;
        lastAttackTime = Time.time;

        if (attackCount < 3)
        {
            Debug.Log("Normal Attack " + attackCount);
            // maybe add normal attack animation logic here later
        }
        else
        {
            Debug.Log("!!! COMBO ATTACK !!!");
            attackCount = 0;
            // could put combo animation here
        }
    }


    #region Dodge stuff

    public float dodgeCooldown = 1f;
    private float lastDodgeTime = -999f;

    public void Dodge()
    {

        if (Time.time < lastDodgeTime + dodgeCooldown)
        {
            Debug.Log("Dodge on cooldown!");
            return;
        }

        lastDodgeTime = Time.time;

        Debug.Log("DODGE!");
    }

    #endregion
}
