using UnityEngine;

public class CarHealth : MonoBehaviour
{
    [SerializeField] private float carMaxHealth;
    private float carCurrentHealth;
    public HP_BarScript hpUIScript;
    [SerializeField] private GameOver_Script gameOverScreen;
    [SerializeField] private ParticleSystem explosionVFX;
    [SerializeField] private AudioClip hitSoundEffect;
    [SerializeField] private AudioClip deathSoundEffect;

    public float CurrentHealth
    {
        get => carCurrentHealth;
        private set // Private - only this script can modify
        {
            carCurrentHealth = Mathf.Clamp(value, 0, carMaxHealth);
        }
    }

    public void CarTakeDamage(float damage)
    {
        carCurrentHealth -= damage;
        hpUIScript.SetHealth(carCurrentHealth);
        AudioManager.instance.PlaySoundFXClipWithRandomPitch(hitSoundEffect, transform, 1f);

        if (carCurrentHealth <= 0)
        {
            GetComponent<CarControl>().enabled = false;

            AudioManager.instance.PlaySoundFXClipWithRandomPitch(deathSoundEffect, transform, 1f);
            Quaternion rotation = Quaternion.Euler(-90f, 0f, 0f);
            gameOverScreen.EnableGameOverScreen();
            Invoke("Death",0.01f);
            Instantiate(explosionVFX, transform.position, rotation);
            
        }
    }

    private void Death()
    {
        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carCurrentHealth = carMaxHealth;
        hpUIScript.SetMaxHealth(carMaxHealth);        

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
