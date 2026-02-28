using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    public float maxHP = 100f;
    public float currentHP = 100f;
    public bool IsAlive => currentHP > 0f;

    public bool isInvulnerable;

    void Awake()
    {
        currentHP = Mathf.Clamp(currentHP, 0f, maxHP);
    }

    public void TakeDamage(float amount)
    {
        if (!isInvulnerable)
        {
            currentHP = Mathf.Max(0f, currentHP - amount);
        }
      

        if (currentHP <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void Heal(float amount)
    {
        if (amount <= 0f) return;
        currentHP = Mathf.Min(maxHP, currentHP + amount);
    }

}