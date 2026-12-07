using System;
using UnityEngine;

// Player health. A short invulnerability window after each hit (the player blinks) stops
// a drone from draining all health in one touch.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    [SerializeField] float invulnerableTime = 1f;
    [SerializeField] Renderer[] blinkRenderers;

    public float Current { get; private set; }
    public float Max => maxHealth;
    public bool IsDead => Current <= 0f;

    public event Action Died;

    float invulnerableUntil;

    void Awake() => Current = maxHealth;

    void Update()
    {
        // Blink while invulnerable.
        bool blinking = Time.time < invulnerableUntil;
        bool visible = !blinking || Mathf.Repeat(Time.time * 10f, 1f) > 0.5f;
        foreach (var r in blinkRenderers) r.enabled = visible;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || Time.time < invulnerableUntil) return;
        Current = Mathf.Max(0f, Current - amount);
        invulnerableUntil = Time.time + invulnerableTime;
        if (IsDead) Died?.Invoke();
    }

    // Returns false when already at full health, so a repair kit isn't wasted.
    public bool Heal(float amount)
    {
        if (IsDead || Current >= maxHealth) return false;
        Current = Mathf.Min(maxHealth, Current + amount);
        return true;
    }
}
