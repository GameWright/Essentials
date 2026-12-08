using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 10;
    [SerializeField] private HeartDisplay[] hearts;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDead => CurrentHealth <= 0;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        RefreshDisplay();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        RefreshDisplay();

        if (IsDead)
            Die();
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
            return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            int healthForThisHeart = CurrentHealth - (i * 2);

            HeartStatus status;

            if (healthForThisHeart >= 2)
                status = HeartStatus.Full;
            else if (healthForThisHeart == 1)
                status = HeartStatus.Half;
            else
                status = HeartStatus.Empty;

            if (hearts[i] != null)
                hearts[i].SetHeartImage(status);
        }
    }

    private void Die()
    {
        Debug.Log("Player died.");
        SceneManager.LoadScene("GameOverScreen");
    }
}
