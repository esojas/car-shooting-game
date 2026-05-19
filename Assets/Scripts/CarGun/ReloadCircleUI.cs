using UnityEngine;
using UnityEngine.UI;

public class ReloadCircleUI : MonoBehaviour
{
    public GunScript gunScript;

    [SerializeField] private Image radialIndicatorUI;
    [SerializeField] private GameObject crosshair;

    private float elapseTime = 0f;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GunIsReloading())
        {
            StartReloadUIAnimation();
        }
        else
        {
            GunFinishReloading();
        }
    }

    private bool GunIsReloading()
    {
        return gunScript.reloading;
    }

    private void GunFinishReloading()
    {
        elapseTime = 0f;
        radialIndicatorUI.fillAmount = 0;
        crosshair.gameObject.SetActive(true);
    }

    private void StartReloadUIAnimation()
    {
        crosshair.gameObject.SetActive(false);

        float animationTime = elapseTime += Time.deltaTime;

        float percentageAnimation = animationTime / gunScript.reloadTime;

        radialIndicatorUI.fillAmount = Mathf.Clamp01(percentageAnimation);
    }
}
