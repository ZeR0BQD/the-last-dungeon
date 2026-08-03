using UnityEngine;
using UnityEngine.UI;

public class MagicPoint : MonoBehaviour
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
            playerHeal.OnManaChanged += UpdateManaBar;
        }
    }

    private void OnDisable()
    {
        if (playerHeal != null)
        {
            playerHeal.OnManaChanged -= UpdateManaBar;
        }
    }

    public void UpdateManaBar(float current, float max)
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.maxValue = max;
        slider.value = current;
    }

    public void MaxMP(float maxMP)
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.maxValue = maxMP;
    }

    public void UpdateMP(float currentMP)
    {
        if (slider == null) slider = GetComponent<Slider>();
        slider.value = currentMP;
    }
}
