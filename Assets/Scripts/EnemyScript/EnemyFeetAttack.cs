using UnityEngine;

public class EnemyFeetAttack : MonoBehaviour
{
    public float maxLifeTime = 5f;
    public float hitBoxSpeed;
    public float vfxYOffset = -0.5f;
    public GameObject vfxPrefab; // Assign your VFX prefab in inspector
    private CarHealth carHealth;
    public float damageFeetAttack;
    [SerializeField] private AudioClip feetAttackSoundEffect;

    private GameObject vfxInstance;

    public void MoveHitboxAttack(float hitboxSpeed)
    {
        transform.position += transform.forward * hitboxSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.layer == 8)
        {
            carHealth = other.GetComponent<CarHealth>();
            carHealth.CarTakeDamage(damageFeetAttack);
        }

    }

    private void RemoveHitbox()
    {
        Invoke("Delay", 0.01f);
    }

    private void Delay()
    {
        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (vfxPrefab != null)
        {
            AudioManager.instance.PlayLoopingSoundFX(feetAttackSoundEffect, transform, 1f);
            Quaternion rotation = Quaternion.Euler(-90f, 0f, 0f);
            Vector3 spawnPosition = transform.position + new Vector3(0, vfxYOffset, 0);
            vfxInstance = Instantiate(vfxPrefab, spawnPosition, rotation, transform);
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
