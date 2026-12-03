using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Slider healthBar;
    public float CurrentHealth => currentHealth;

    private float currentHealth;

    void Awake()
    {
        currentHealth = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        healthBar.value = currentHealth;

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        Debug.Log(name + " was defeated");
        // later: disable controls, play animation, show a win screen
        GetComponent<PlayerController>().enabled = false;
    }

    // TEMPORARY test: press H to take 10 damage. Delete this later.
    void Update()
    {
        if (Keyboard.current.hKey.wasPressedThisFrame)
            TakeDamage(10f);
    }
}
