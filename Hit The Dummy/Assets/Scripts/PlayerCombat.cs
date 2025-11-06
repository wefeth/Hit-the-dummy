using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    public float comboResetTime = 1.0f;

    private int attackCount = 0;
    private float lastAttackTime = 0f;

    public void Attack()
    {
        float timeNow = Time.time;

        // stuff that resets the combo if youre too slow
        if (timeNow - lastAttackTime > comboResetTime)
            attackCount = 0;

        attackCount++;
        lastAttackTime = timeNow;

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
}
