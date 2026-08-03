using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private PlayerHeal playerHeal;
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerHeal = playerObj.GetComponent<PlayerHeal>();
        }
    }

    private void OnEnable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnHealthChanged += UpdateHealthBar;
        }
    }

    private void OnDisable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnHealthChanged -= UpdateHealthBar;
        }
    }

    public void UpdateHealthBar(float current, float max)
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.maxValue = max;
        slider.value = current;
    }

    public void MaxHeal(float maxHeal)
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.maxValue = maxHeal;
    }

    public void UpdateHeal(float currentHeal)
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.value = currentHeal;
    }
}