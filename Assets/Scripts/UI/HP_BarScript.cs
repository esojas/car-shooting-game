using UnityEngine;
using UnityEngine.UI;

public class HP_BarScript : MonoBehaviour
{
    public Slider hpBar_Slider;


    public void SetMaxHealth(float health)
    {
        hpBar_Slider.maxValue = health;
        hpBar_Slider.value = health;
    }

    public void SetHealth(float health)
    {
        hpBar_Slider.value = health;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hpBar_Slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
