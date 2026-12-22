using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 1500;
    [SerializeField] private int currentHealth;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDestroyed => currentHealth == 0;

    public event Action Destroyed;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
{
    if (amount <= 0 || IsDestroyed)
        return;

    currentHealth = Mathf.Max(0, currentHealth - amount);
    GetComponent<HitFlash>()?.Play();

    bool buildingDestroyed = IsDestroyed && TryGetComponent<TowerAttack>(out _);
    ArenaCue cue = buildingDestroyed ? ArenaCue.Collapse : ArenaCue.Impact;

    ArenaAudio.Instance?.Burst(
        transform.position,
        cue,
        GetComponentInChildren<SpriteRenderer>()
    );

    if (IsDestroyed)
    {
        gameObject.SetActive(false);
        Destroyed?.Invoke();
    }
}
    public void Heal(int amount)
    {
    if (amount <= 0 || IsDestroyed)
        return;

    currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    [ContextMenu("Test Damage 500")]
    private void TestDamage()
    {
        if (Application.isPlaying)
            TakeDamage(500);
    }
}
