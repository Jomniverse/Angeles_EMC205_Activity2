using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    public Health target;
    public Vector3 offset = new Vector3(0, 2f, 0); 
    Slider slider;
    Camera cam;
    public TMP_Text statusEffect;

    void Awake()
    {
        slider = GetComponentInChildren<Slider>();
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (target == null) return;

        slider.value = target.currentHP / target.maxHP;

        transform.position = target.transform.position + offset;

        transform.LookAt(
            transform.position + cam.transform.rotation * Vector3.forward,
            cam.transform.rotation * Vector3.up
        );

        UpdateInvulnerableText();
    }

    void UpdateInvulnerableText()
    {
        if (target.isInvulnerable)  
            statusEffect.text = "Invulnerable";
        else
            statusEffect.text = "";
    }
}