using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    public event Action<float, float> OnHealthChanged;
    public bool isPlayerDead;
    void Start()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        OnHealthChanged.Invoke(currentHealth,maxHealth);
        if (currentHealth<=0)
        {
            Debug.Log("Player died");
            // Destroy(gameObject);
            isPlayerDead=true;
        }
    }
}
