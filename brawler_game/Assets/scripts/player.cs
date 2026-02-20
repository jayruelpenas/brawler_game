using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float health = 100.0f;
    public float maxHealth = 100.0f;
    public Health Healthbar;

    void Update()
    {
        Healthbar.targetFillAmount = health / maxHealth;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("Mouse Clicked");
            TakeDamage(10.0f);
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TakeDamage(10.0f);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        health = Mathf.Max(health, 0.0f);
    }
}
