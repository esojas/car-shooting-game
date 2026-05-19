using UnityEngine;
public class SungDoDog_Script : MonoBehaviour
{
    [SerializeField] private GameObject sungDoDogHead;
    [SerializeField] private GameObject player;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioClip barkSoundEffect;

    [Header("Detection")]
    public float flipDistance = 5f;
    public float lookDistance = 10f;

    [Header("Fix Look Direction")]
    public bool invertLookDirection = true;

    [Header("Smooth Rotation")]
    public float rotationSpeed = 5f;

    [Header("Rotation Limits")]
    public float maxYawAngle = 80f;
    public float maxPitchAngle = 45f;

    private Quaternion defaultHeadRotation;
    private bool hasBarked = false; // Track if already barked

    void Start()
    {
        defaultHeadRotation = sungDoDogHead.transform.localRotation;
    }

    void Update()
    {
        CheckIfPlayerNear();
    }

    private void PlayFlipAnimation()
    {
        if (!hasBarked) // Only bark once
        {
            AudioManager.instance.PlaySoundFXClipWithRandomPitch(barkSoundEffect, transform, 0.5f);
            hasBarked = true;
        }
        animator.SetBool("Flip", true);
    }

    private void CheckIfPlayerNear()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance <= flipDistance)
        {
            PlayFlipAnimation();

            sungDoDogHead.transform.localRotation = Quaternion.Lerp(
                sungDoDogHead.transform.localRotation,
                defaultHeadRotation,
                Time.deltaTime * rotationSpeed
            );
        }
        else if (distance <= lookDistance)
        {
            Vector3 directionToPlayer = player.transform.position - sungDoDogHead.transform.position;

            if (invertLookDirection)
            {
                directionToPlayer = -directionToPlayer;
            }

            Vector3 localDirection = sungDoDogHead.transform.parent.InverseTransformDirection(directionToPlayer);
            float angleToPlayer = Vector3.Angle(Vector3.forward, new Vector3(localDirection.x, 0, localDirection.z));

            if (angleToPlayer <= maxYawAngle)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);

                Vector3 eulerAngles = targetRotation.eulerAngles;
                float pitch = eulerAngles.x;

                if (pitch > 180) pitch -= 360;

                pitch = Mathf.Clamp(pitch, -maxPitchAngle, maxPitchAngle);
                eulerAngles.x = pitch;
                targetRotation = Quaternion.Euler(eulerAngles);

                sungDoDogHead.transform.rotation = Quaternion.Slerp(
                    sungDoDogHead.transform.rotation,
                    targetRotation,
                    Time.deltaTime * rotationSpeed
                );
            }
            else
            {
                sungDoDogHead.transform.localRotation = Quaternion.Lerp(
                    sungDoDogHead.transform.localRotation,
                    defaultHeadRotation,
                    Time.deltaTime * rotationSpeed
                );
            }

            // Reset bark flag when player leaves flip distance
            hasBarked = false;
            animator.SetBool("Flip", false);
        }
        else
        {
            sungDoDogHead.transform.localRotation = Quaternion.Lerp(
                sungDoDogHead.transform.localRotation,
                defaultHeadRotation,
                Time.deltaTime * rotationSpeed
            );

            // Reset bark flag when player is far away
            hasBarked = false;
            animator.SetBool("Flip", false);
        }
    }
}