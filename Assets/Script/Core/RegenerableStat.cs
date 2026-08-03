using System;
using UnityEngine;

[Serializable]
public class RegenerableStat
{
    [SerializeField] private float maxValue = 100f;
    [SerializeField] private float regenPerSecond = 0f;

    private float currentValue;

    public event Action<float, float> OnValueChanged;
    public event Action OnDepleted;

    public float Current => currentValue;
    public float Max => maxValue;
    public float RegenPerSecond => regenPerSecond;

    public void Initialize()
    {
        currentValue = maxValue;
        OnValueChanged?.Invoke(currentValue, maxValue);
    }

    public void Tick(float deltaTime)
    {
        if (regenPerSecond <= 0f || currentValue >= maxValue || currentValue <= 0f)
            return;

        currentValue += regenPerSecond * deltaTime;
        if (currentValue > maxValue) currentValue = maxValue;
        OnValueChanged?.Invoke(currentValue, maxValue);
    }

    public void Decrease(float amount)
    {
        if (amount <= 0f) return;
        currentValue -= amount;
        if (currentValue < 0f) currentValue = 0f;
        OnValueChanged?.Invoke(currentValue, maxValue);

        if (currentValue <= 0f)
            OnDepleted?.Invoke();
    }

    public void Increase(float amount)
    {
        if (amount <= 0f) return;
        currentValue += amount;
        if (currentValue > maxValue) currentValue = maxValue;
        OnValueChanged?.Invoke(currentValue, maxValue);
    }

    public bool HasEnough(float amount) => currentValue >= amount;
    public void SetRegenRate(float rate) => regenPerSecond = rate;
}
