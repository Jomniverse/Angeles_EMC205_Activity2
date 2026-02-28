using System.Collections;
using UnityEngine;

public class LambsRespite : MonoBehaviour
{
    public float duration = 4f;
    public float radius = 8f;
    public float healthTreshold = 0.1f;
    public float heal = 0.10f;

    float timer;

    void Start()
    {
        timer = duration;

        transform.localScale = Vector3.one * radius * 2f;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        ApplyHPFloor();

        if (timer <= 0f)
        {
            EndUlt();
        }
    }

    void ApplyHPFloor()
    {
        Health[] units = FindObjectsByType<Health>(FindObjectsSortMode.None);

        foreach (var unit in units)
        {
            float distance = Vector3.Distance(transform.position, unit.transform.position);

            if (distance <= radius)
            {
                float minHP = unit.maxHP * healthTreshold;

                if (unit.currentHP <= minHP)
                {
                    unit.isInvulnerable = true;
                }
                else
                {
                    unit.isInvulnerable = false;
                }
            }
        }
    }

    void EndUlt()
    {
        Health[] units = FindObjectsByType<Health>(FindObjectsSortMode.None);

        foreach (var unit in units)
        {
            float distance = Vector3.Distance(transform.position, unit.transform.position);

            if (distance <= radius)
            {
                float healAmount = unit.maxHP * heal;
                unit.Heal(healAmount);
            }

            unit.isInvulnerable = false;
        }

        Destroy(gameObject);
    }
}