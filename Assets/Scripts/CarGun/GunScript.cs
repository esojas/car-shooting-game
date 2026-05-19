using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.VFX;

public class GunScript : MonoBehaviour
{
    [Header("Gun Settings")]
    public float range = 100f;
    public float fireRate = 15f;
    public int reloadTime = 2;
    [SerializeField] private int magazineSize;
    public int MagazineSize => magazineSize;
    public float spread;

    public int BulletsLeft { get;private set;}
    public bool reloading;

    [Header("Bullet Setting")]
    public GameObject bullet;
    public float shootForce, upwardForce;

    // Reference
    [Header("References")]
    public VisualEffect vfx;
    public Transform shootPoint;
    public Transform gunObject;
    public Camera fpsCamera;
    public CinemachineCamera cineMachine;
    private string currentAnimation = "";  
    private Animator animator;
    [SerializeField] private AudioClip shootSoundEffect;
    [SerializeField] private AudioClip reloadSoundEffect;

    private float nextTimeToFire = 0f;
    [SerializeField] private CarControl carControlScript;

    private void Awake()
    {
        BulletsLeft = MagazineSize;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void PlayAnimation(string animation)
    {
        if (animation != currentAnimation)
        {
            currentAnimation = animation;
            animator.SetTrigger(animation);
        }
        animator.ResetTrigger(animation);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 cameraPosition = cineMachine.transform.forward;

        

        //float distance = 50;

        gunObject.rotation = Quaternion.LookRotation(cameraPosition);

        Debug.DrawRay(gunObject.transform.position, gunObject.transform.forward * range, Color.red);
        
        if (!carControlScript.isPauseMenuVisible)
        {
            MyInput();
        }

    }

    public void MyInput()
    {
        bool fireButtonPressed = Input.GetMouseButton(0);
        bool reloadButtonPressed = Input.GetKeyDown(KeyCode.R);

        if (reloadButtonPressed && BulletsLeft < MagazineSize && !reloading)
        {
            Reload();
            AudioManager.instance.PlaySoundFXClipWithRandomPitch(reloadSoundEffect, transform, 1f);
        }

        if (fireButtonPressed && Time.time >= nextTimeToFire && BulletsLeft > 0 && !reloading)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            animator.SetTrigger("IsShooting");
            vfx.Play();
            AudioManager.instance.PlaySoundFXClipWithRandomPitch(shootSoundEffect, transform, 1f);
            Shoot();
        }
    }

    public void Shoot()
    {
        RaycastHit hit;
        Ray fpsRayCam = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Vector3 targetPoint;

        if (Physics.Raycast(fpsRayCam, out hit, range))
        {
            targetPoint = hit.point;

            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
        }
        else
        {
            targetPoint = fpsRayCam.GetPoint(75);
        }

        Vector3 directionWithoutSpread = targetPoint - shootPoint.position;

        GameObject currentBullet = Instantiate(bullet, shootPoint.position, Quaternion.identity);

        currentBullet.transform.forward = directionWithoutSpread.normalized;

        currentBullet.GetComponent<Rigidbody>().AddForce(directionWithoutSpread.normalized * shootForce, ForceMode.Impulse);

        Debug.Log(BulletsLeft);

        --BulletsLeft;
    }

    private void Reload()
    {
        reloading = true;

        Invoke("ReloadFinished", reloadTime);
    }

    private void ReloadFinished()
    {
        BulletsLeft = MagazineSize;
        reloading = false;

    }

}
