using UnityEngine;

public class Hit : MonoBehaviour
{
    public float damage;
    private CarHealth carHealthScript;

    private void OnTriggerEnter(Collider collision)
    {
        GameObject player = collision.gameObject;
        carHealthScript = player.GetComponent<CarHealth>();

        carHealthScript.CarTakeDamage(damage);
        Debug.Log("Car taken damage");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
