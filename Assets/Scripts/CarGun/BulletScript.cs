using UnityEngine;
public class BulletScript : MonoBehaviour
{
    [Header("References")]
    public float bulletDamage = 10f;
    public Rigidbody rb;
    public GameObject explosion;
    public LayerMask whatIsEnemy;
    public float maxCollision;
    public float maxLifeTime = 5f;
    public bool explodeOnTouch = true;
    
    [Header("Damage Scaling")]
    public float maxDamageMultiplier = 3f; // 3x damage at close range
    public float maxRange = 50f; // max distance for damage scaling
    public float minRange = 5f; // min distance for max damage
    
    private Vector3 shooterPosition; // Store where bullet was shot from
    
    int collisions;

    void Start()
    {
        // Store the shooter's position when bullet spawns
        shooterPosition = transform.position;
    }
    
    private void Explode()
    {
        if (explosion != null) Instantiate(explosion, transform.position, Quaternion.identity);
        Invoke("Delay", 0.01f);
    }
    
    private void Delay()
    {
        Destroy(gameObject);
    }

    void Update()
    {
        maxLifeTime -= Time.deltaTime;
        if (maxLifeTime <= 0) Explode();
        if (collisions > maxCollision) Explode();
    }

    private void OnTriggerEnter(Collider collision)
    {
        collisions++;
        if (collision.gameObject.layer == whatIsEnemy && explodeOnTouch)
        {
            // Calculate distance from shooter to enemy
            float distance = Vector3.Distance(shooterPosition, collision.transform.position);
            
            // Calculate damage multiplier (closer = more damage)
            float t = Mathf.InverseLerp(maxRange, minRange, distance);
            float damageMultiplier = Mathf.Lerp(1f, maxDamageMultiplier, t);
            
            float finalDamage = bulletDamage * damageMultiplier;
            
            Debug.Log($"Distance: {distance:F1}m | Damage: {finalDamage:F1}");
            
            // Apply damage here (you'll need to add this to your enemy script)
            // collision.collider.GetComponent<EnemyHealth>().TakeDamage(finalDamage);
            
            Explode();
        }
        
        if (collision.gameObject.layer == 6 && explodeOnTouch) Explode();
    }
}