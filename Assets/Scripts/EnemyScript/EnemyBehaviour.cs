using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class EnemyBehaviour : MonoBehaviour
{
    [Header("Attack Hitbox Reference")]
    [SerializeField] private GameObject feetAttack_Hitbox;
    public float feetAttackAmount;
    [SerializeField] private GameObject slamAttack_Hitbox;
    public float slamAttackAmount;

    [Header("Stage1")]
    public float enemyWalkSpeed_Phase1 = 2f;
    public float enemyFeetAttackSpeed = 10f;

    [Header("Stage2")]
    public float enemyWalkSpeed_Phase2 = 2f;
    public float enemySlamAttackSpeed = 2f;
    [SerializeField] private float headWeight = 1f; // 0 to 1
    //[SerializeField] private float chaseRange = 10f;
    //[SerializeField] private float attackRange = 2f;

    [Header("References")]
    public GameObject player;
    public NavMeshAgent agent;
    public Animator animator;
    [SerializeField] float enemyAttackRotationSpeed; // how fast the enemy snaps to the player direction when attacking

    [Header("Sound Effect")]
    [SerializeField] private AudioClip roarSoundEffect;
    [SerializeField] private AudioClip walkSoundEffect;
    [SerializeField] private AudioClip slamAttackSoundEffect;
    [SerializeField] private AudioClip jumpSoundEffect;
    [SerializeField] private AudioClip jumpWindSoundEffect;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
    }

    public void PlayWalkSoundEffect()
    {
        AudioManager.instance.PlaySoundFX3DWithPitch(walkSoundEffect, transform, 0.9f,40f,110f);
    }

    public void PlaySlamSoundEffect()
    {
        AudioManager.instance.PlaySoundFXClipWithRandomPitch(slamAttackSoundEffect, transform, 1f);
    }

    public void PlayRoarSoundEffect()
    {
        AudioManager.instance.PlaySoundFXClip(roarSoundEffect, transform, 0.8f);
    }

    public void PlayJumpSoundEffect()
    {
        AudioManager.instance.PlaySoundFX3DWithPitch(jumpSoundEffect, transform, 0.9f, 40f, 120f);
    }
    public void PlayJumpWindSoundEffect()
    {
        AudioManager.instance.PlaySoundFX3DWithPitch(jumpWindSoundEffect, transform, 0.9f, 40f, 120f);
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (player.transform != null)
        {
            // Make head look at player's head height
            Vector3 lookPos = player.transform.position + Vector3.up * 1.5f;

            animator.SetLookAtWeight(headWeight);
            animator.SetLookAtPosition(lookPos);
        }
    }

    public void WalkToPlayer(bool stage2)
    {
        if (stage2)
        {
            agent.speed = enemyWalkSpeed_Phase2;
            agent.SetDestination(player.transform.position);
        }
        else // Later in stage2
        {
            agent.speed = enemyWalkSpeed_Phase1;
            agent.SetDestination(player.transform.position);
        }
    }

    public void StopAndAttack()
    {
        agent.SetDestination(transform.position);
    }

    public void Idle()
    {
        agent.SetDestination(transform.position);
    }

    public void FeetAttack()
    {
        Vector3 pos = transform.position;

        GameObject feetAttack_Clone = Instantiate(feetAttack_Hitbox, pos, transform.rotation);

        EnemyFeetAttack enemyFeetAttack_Script = feetAttack_Clone.GetComponent<EnemyFeetAttack>();

        enemyFeetAttack_Script.damageFeetAttack = feetAttackAmount;

        enemyFeetAttack_Script.hitBoxSpeed = enemyFeetAttackSpeed;

    }

    public void SlamAttack()
    {
        Vector3 pos = transform.position;

        GameObject slamAttack_Clone = Instantiate(slamAttack_Hitbox, pos, transform.rotation);

        EnemySlamAttack slamFeetAttack_Script = slamAttack_Clone.GetComponent<EnemySlamAttack>();

        slamFeetAttack_Script.damageSlamAttack = slamAttackAmount;

        slamFeetAttack_Script.hitBoxSpeed = enemySlamAttackSpeed;
    }

    private void OnDrawGizmos()
    {
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
