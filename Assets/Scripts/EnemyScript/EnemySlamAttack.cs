using UnityEngine;

public class EnemySlamAttack : MonoBehaviour
{
    public float maxLifeTime = 5f;
    public float hitBoxSpeed;
    public float vfxYOffset = -0.5f;
    public GameObject vfxPrefab; // Assign your VFX prefab in inspector
    private Vector3 centerPosition;
    private ParticleSystem vfxParticleSystem;
    private float vfxInitialRadius;
    private float initialScale;
    private GameObject vfxInstance;
    private CarHealth carHealth;
    public float damageSlamAttack;
    [SerializeField] private AudioClip feetAttackSoundEffect;
    public void MoveHitboxAttack(float hitboxSpeed)
    {
        transform.localScale += transform.localScale * hitboxSpeed * Time.deltaTime;

        // VFX
        if (vfxParticleSystem != null)
        {
            // Calculate the scale multiplier
            float scaleMultiplier = transform.localScale.x / initialScale;

            // Access and modify the Shape module
            var shape = vfxParticleSystem.shape;
            shape.radius = vfxInitialRadius * scaleMultiplier;

            // If you also want to scale the radius thickness:
            // shape.radiusThickness = yourValue;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 8)
        {
            carHealth = other.GetComponent<CarHealth>();
            carHealth.CarTakeDamage(damageSlamAttack);
        }
    }

    private void RemoveHitbox()
    {
        Invoke("Delay", 0.01f);
    }

    private void Delay()
    {
        if (vfxInstance != null)
        {
            vfxParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);

            // Get particle lifetime to know when to destroy
            float maxLifetime = vfxParticleSystem.main.startLifetime.constantMax;

            Destroy(vfxInstance, maxLifetime);
        }
        else if (vfxInstance != null)
        {
            Destroy(vfxInstance);
        }

        // Disable collider immediately
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        // Destroy hitbox immediately
        Destroy(gameObject);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        initialScale = transform.localScale.x;
        centerPosition = transform.position;
        if (vfxPrefab != null)
        {
            AudioManager.instance.PlayLoopingSoundFX3DWithPitch(feetAttackSoundEffect, transform, 0.7f, 20f,130f);
            Quaternion rotation = Quaternion.Euler(-90f, 0f, 0f);
            Vector3 spawnPosition = centerPosition + new Vector3(0, vfxYOffset, 0);
            vfxInstance = Instantiate(vfxPrefab, spawnPosition, rotation);

            vfxParticleSystem = vfxInstance.GetComponent<ParticleSystem>();
            if (vfxParticleSystem != null)
            {
                // Get the initial radius from the Shape module
                var shape = vfxParticleSystem.shape;
                vfxInitialRadius = shape.radius;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        maxLifeTime -= Time.deltaTime;

        if (maxLifeTime <= 0) RemoveHitbox();

        MoveHitboxAttack(hitBoxSpeed);
    }
}
