using UnityEngine;

public class Boss_Walk : StateMachineBehaviour
{
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float minAttackRange;
    [SerializeField] private float maxAttackRange;
    [SerializeField] private float attackRange;
    [SerializeField] private float slamAttackRange;
    [SerializeField] float enemyAttackRotationSpeed; // how fast the enemy snaps to the player direction when attacking
    [Header("Attack Weights")]
    [SerializeField] private float attack1Weight = 60f; // 60% chance
    [SerializeField] private float attack2Weight = 40f; // 40% chance

    private Transform player;
    private EnemyHealth enemyHealthScript;
    private EnemyBehaviour enemyBehaviourScript;
    private Transform enemy;
    private float randomValue;
    private bool hasAttacked = false;
    private float distanceToPlayer;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            enemyBehaviourScript.Idle(); // or StopAndWait()
            animator.SetBool("Idle", true);
            return;
        }

        player = playerObject.transform;
        enemy = animator.GetComponent<Transform>();
        attackRange = Random.Range(minAttackRange, maxAttackRange);

        enemyBehaviourScript = animator.GetComponent<EnemyBehaviour>();
        enemyHealthScript = animator.GetComponent<EnemyHealth>();
        hasAttacked = false;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player == null)
        {
            enemyBehaviourScript.Idle(); // or StopAndWait()
            animator.SetBool("Idle", true);
            return;
        }

        distanceToPlayer = Vector3.Distance(enemy.transform.position, player.transform.position);

        LookAtPlayer();

        if (distanceToPlayer <= attackRange && !hasAttacked)
        {
            enemyBehaviourScript.StopAndAttack();
            hasAttacked = true;
            PerformAttack(animator, animator.GetBool("Stage2"));
        }
        else if (distanceToPlayer <= chaseRange && !hasAttacked)
        {
            // Chase player
            enemyBehaviourScript.WalkToPlayer(animator.GetBool("Stage2"));
        }
        else
        {
            // Idle/patrol
            enemyBehaviourScript.Idle(); // or StopAndWait()
            animator.SetBool("Idle", true);
        }
       

        if (enemyHealthScript.CurrentHealth < 135 && animator.GetBool("Roar") == false)
        {
            animator.SetBool("Stage2", true);
            animator.SetBool("Roar", true);
            if (animator.GetBool("Roar")) enemyBehaviourScript.Idle();
        }

    }

    private void LookAtPlayer()
    {
        // Look at player while attacking
        // Get direction to player
        Vector3 direction = (player.transform.position - enemy.transform.position).normalized;

        // Calculate target rotation
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Smoothly rotate towards target
        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRotation, enemyAttackRotationSpeed * Time.deltaTime);

    }

    private void PerformAttack(Animator animator, bool isStage2)
    {

        if (isStage2)
        {
            // Generate random value NOW, when actually attacking
            float totalWeight = attack1Weight + attack2Weight;
            float randomValue = Random.Range(0f, totalWeight);

            Debug.Log($"Stage 2 Attack - Random: {randomValue}, Attack1Weight: {attack1Weight}");

            if (randomValue < attack1Weight && distanceToPlayer >= slamAttackRange)
            {
                animator.SetTrigger("Attack");
                Debug.Log("Performing Normal Attack");
            }
            else
            {
                animator.SetTrigger("SlamAttack");
                Debug.Log("Performing Slam Attack");
            }
        }
        else
        {
            // Stage 1: Only normal attack
            animator.SetTrigger("Attack");
            Debug.Log("Stage 1 - Normal Attack");
        }
        animator.SetBool("Idle", true);
    }


    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("SlamAttack");
        animator.ResetTrigger("Attack");
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
