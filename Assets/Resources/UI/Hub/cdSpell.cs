using UnityEngine;
using UnityEngine.UI;

public class cdSpell : MonoBehaviour
{
    private Slider slider;
    public float maxCD;
    public bool checkCD;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Update()
    {
        if (maxCD > 0f)
        {
            slider.value = maxCD;
            maxCD -= Time.deltaTime;
        }

        checkCD = maxCD <= 0f;
    }

    public void setMaxCD(float maxCD)
    {
        slider.maxValue = maxCD;
        this.maxCD = maxCD;
    }
}
