using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Slider healthBar;

    private float currentHealth;
    private SpriteJuice juice;

    public float CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0f;

    void Awake()
    {
        juice = GetComponent<SpriteJuice>();
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        if (healthBar != null) healthBar.value = currentHealth;

        if (currentHealth <= 0f) Die();
        else if (juice != null) juice.Flash();
    }

    private void Die()
    {
        Debug.Log(name + " was defeated");

        var controller = GetComponent<PlayerController>();
        if (controller != null) controller.enabled = false;   // locks controls

        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (juice != null) juice.SetDefeated();

        var timer = FindFirstObjectByType<FightTimer>();
        if (timer != null) timer.StopTimer();
    }
}
