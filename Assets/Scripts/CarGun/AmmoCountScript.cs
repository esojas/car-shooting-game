using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AmmoCountScript : MonoBehaviour
{
    [SerializeField] private GunScript gunScript;
    TextMeshProUGUI ammoText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ammoText = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        ammoText.text = gunScript.BulletsLeft.ToString();
    }
}
