using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private GameObject youWontText;
    [SerializeField] private GameObject sungDoDogNormal;
    [SerializeField] private float enemyMaxHealth = 150f;
    private float enemyCurrentHealth;
    [SerializeField] private EnemyHitbox[] hitboxes;
    [SerializeField] private Canvas EnemyUI;
    [SerializeField] private Camera cameraPlayer;
    [SerializeField] private HP_BarScript healthBarUI;
    [SerializeField] private AudioClip hitSoundEffect;
    [SerializeField] private AudioClip deathSoundEffect;
    [SerializeField] private AudioClip enemyMusicLoop; 
    private AudioSource loopingMusicSource; 

    public float CurrentHealth
    {
        get => enemyCurrentHealth;
        private set // Private - only this script can modify
        {
            enemyCurrentHealth = Mathf.Clamp(value, 0, enemyMaxHealth);

        }
    }

    void OnEnable()
    {
        foreach(var hitbox in hitboxes)
        {
            hitbox.OnHitboxEntered += TakeDamage;
        }

    }

    void OnDisable()
    {
        foreach (var hitbox in hitboxes)
        {
            hitbox.OnHitboxEntered -= TakeDamage;
        }
    }

    private void HealthBarFacePlayer()
    {
        EnemyUI.transform.rotation = Quaternion.LookRotation(transform.position - cameraPlayer.transform.position);
    }

    public void TakeDamage(Collider collider, float multiplier)
    {
        BulletScript bullet = collider.gameObject.GetComponent<BulletScript>();

        float finalDamage = bullet.bulletDamage * multiplier;

        CurrentHealth -= finalDamage;

        healthBarUI.hpBar_Slider.value = CurrentHealth;

        AudioManager.instance.PlaySoundFX3DWithPitch(hitSoundEffect,transform,0.8f,40f,140f);

        if (CurrentHealth <= 0)
        {
            youWontText.SetActive(true);
            sungDoDogNormal.transform.position = transform.position;
            sungDoDogNormal.transform.rotation = transform.rotation;
            sungDoDogNormal.SetActive(true);
            AudioManager.instance.PlaySoundFXClip(deathSoundEffect,transform,1f);
            Invoke("Death",0.01f);
        }
    }

    public void Death()
    {
        if (loopingMusicSource != null)
        {
            loopingMusicSource.Stop();
            Destroy(loopingMusicSource.gameObject);
        }

        Destroy(gameObject);

        Destroy(gameObject);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (enemyMusicLoop != null)
        {
            loopingMusicSource = AudioManager.instance.PlayLoopingMusic(enemyMusicLoop, 0.35f);
        }
    }

    private void Awake()
    {
        healthBarUI = EnemyUI.GetComponentInChildren<HP_BarScript>();

        enemyCurrentHealth = enemyMaxHealth;

        if (healthBarUI != null) healthBarUI.hpBar_Slider.maxValue = enemyMaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        HealthBarFacePlayer();
    }
}
