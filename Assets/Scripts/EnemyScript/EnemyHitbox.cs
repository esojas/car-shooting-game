using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    [SerializeField] private float damageMultiplier;

    public event System.Action<Collider, float> OnHitboxEntered;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            OnHitboxEntered?.Invoke(collision, damageMultiplier);
        }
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
