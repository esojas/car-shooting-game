using JetBrains.Annotations;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.Burst.CompilerServices;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using static UnityEngine.Analytics.IAnalytic;

public class CarSettings : MonoBehaviour
{
    [Header("Car Control")]
    public CarControl carControlScript;
    public float downwardForce;

    [Header("Accel Setting")]
    public float accelSpeed = 1f;
    public float reverseSpeed = 0.5f;
    public Transform carTransform;
    public float carTopSpeed;
    public AnimationCurve powerCurve;
    private Vector3 currentCarLocalVelocity = Vector3.zero;
    private float carVelocityRatio = 0f;

    [Header("Suspension Settings")]
    public float springStrength = 100.0f;
    public float springDamper = 1.0f;

    [Header("Steering Settings")]
    public float minSpeedForDrift = 6f;
    public float minAngleForDrift = 5f;
    public float frontTireGripFactor = 0.02f;
    public float rearTireGripFactor = 0.03f;
    public float tireMass = 1.0f;
    public float tireRadius = 0.35f;
    public float rotationSpeed = 100f;
    [SerializeField] private TrailRenderer[] tyreMarks;
    [SerializeField] private ParticleSystem[] tyreSmokes;
    private bool isDrifting = false;
    private float driftAngle = 0f;

    [Header("Dash Settings")]
    public float dashForce = 10f;
    public LayerMask groundLayer;
    private float lastDashTime = -Mathf.Infinity;
    private float dashCooldown = 1f; // Adjust cooldown duration

    [SerializeField] private Rigidbody carRigidBody;
    public float rayDistance = 0.2f;
    public float suspensionRestDist = 0.2f;
    public Transform[] tireTransform;

    [Header("Sound effects")]
    [SerializeField] private AudioSource engineSound, skidSound;
    [SerializeField]
    [Range(0, 1)] private float minEnginePitch = 1f;
    [SerializeField]
    [Range(1, 5)] private float maxEnginePitch = 5f;
    [SerializeField]
    [Range(0, 1)] private float minSkidPitch = 1f;
    [SerializeField]
    [Range(1, 3)] private float maxSkidPitch = 3f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carControlScript = GetComponent<CarControl>();

        carRigidBody.centerOfMass = new Vector3(0, -0.25f, 0);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CalculateCarVelocity();
        PlayVFX();

        foreach (var tires in tireTransform)
        {
            CarDash();
            CheckOnGround(tires);
            RotateTireVisual(tires);
        }

        foreach (var wheel in carControlScript.steeringWheels)
        {
            CarSteering(wheel, frontTireGripFactor);
        }

        foreach (var wheel in carControlScript.brakingWheels)
        {
            CarSteering(wheel, rearTireGripFactor);
            CheckOnGroundBrakingTires(wheel);
        }

        CheckCarUpsideDown();
        EngineSound();
    }

    private void CalculateCarVelocity()
    {
        currentCarLocalVelocity = transform.InverseTransformDirection(carRigidBody.linearVelocity);
        carVelocityRatio = currentCarLocalVelocity.z / carTopSpeed;
    }

    private void EngineSound()
    {
        engineSound.pitch = Mathf.Lerp(minEnginePitch, maxEnginePitch, Mathf.Abs(carVelocityRatio));
    }

    private void ToggleSkidSound(bool toggle)
    {
        skidSound.pitch = UnityEngine.Random.Range(minSkidPitch, maxSkidPitch);
        skidSound.mute = !toggle;
    }

    private void CarDash()
    {
        if (carControlScript.IsCarDashPressed() &&
        carControlScript.isCarOnGround &&
        Time.time >= lastDashTime + dashCooldown)
        {
            Vector3 dashVelocity = transform.forward * dashForce; // e.g., dashSpeed = 20f
            dashVelocity.y = carRigidBody.linearVelocity.y; // Preserve vertical velocity
            carRigidBody.linearVelocity = dashVelocity;

            lastDashTime = Time.time;
            Debug.Log("car dashed!");
        }
    }

    private void CheckOnGround(Transform tire)
    {
        Ray tireRay = new Ray(tire.position, -tire.up);
        Debug.DrawRay(tireRay.origin, tireRay.direction * rayDistance,Color.red);
        RaycastHit tireRayHit;
        bool isTireTouchingGround = Physics.Raycast(tireRay, out tireRayHit, rayDistance, groundLayer);

        if (isTireTouchingGround)
        {
            ConstantDownwardForce(tire);
            CarSuspension(tire, tireRayHit);
            CarAccel(tire, tireRayHit);
            carControlScript.isCarOnGround = true;
        }
        else
        {
            carControlScript.isCarOnGround = false;
        }
    }



    private void ConstantDownwardForce(Transform tire) // Prevent flipping
    {
        carRigidBody.AddForceAtPosition(-transform.up * downwardForce, tire.position);
    }

    private void CarSteering(Transform tire, float tireGripFactor)
    {
        Vector3 steeringDir = tire.right;

        Vector3 tireWorldVel = carRigidBody.GetPointVelocity(tire.position);

        float steeringVel = Vector3.Dot(steeringDir, tireWorldVel);

        float desiredVelChange = -steeringVel * tireGripFactor;

        float desiredAccel = desiredVelChange / Time.deltaTime;

        carRigidBody.AddForceAtPosition(steeringDir * tireMass * desiredAccel, tire.position);
    }

    private float AccelInput()
    { 
        if (carControlScript.IsCarMoveForwardPressed())
        { 
            return accelSpeed;
        }

        if (carControlScript.IsCarMoveBackwardPressed())
        {
            return reverseSpeed * -1;
        }

        return 0;
    }

    private void CarSuspension(Transform tire, RaycastHit tireRay)
    {
        Vector3 springDir = tire.up;

        Vector3 tireWordVel = carRigidBody.GetPointVelocity(tire.position);

        float offset = suspensionRestDist - tireRay.distance;
        float visualOffset = (suspensionRestDist - tireRay.distance)-0.1f;

        float vel = Vector3.Dot(springDir, tireWordVel);

        float force = (offset * springStrength) - (vel * springDamper);

        carRigidBody.AddForceAtPosition(springDir * force, tire.position);


        Transform visualMesh = tire.GetChild(0); ; // Replace with your actual child name or make it a public field
        Vector3 localSpringDir = tire.InverseTransformDirection(springDir);

        visualMesh.localPosition = -localSpringDir * visualOffset;
    }

    private void CarDeccel(Transform tire, RaycastHit tireRay)
    {
        float floorFriction = 0.01f;

        Vector3 steeringDir = carTransform.forward;

        Vector3 tireWorldVel = carRigidBody.GetPointVelocity(tire.position);

        float steeringVel = Vector3.Dot(steeringDir, tireWorldVel);

        float desiredVelChange = -steeringVel * floorFriction;

        float desiredAccel = desiredVelChange / Time.deltaTime;

        carRigidBody.AddForceAtPosition(steeringDir * tireMass * desiredAccel, tire.position);
    }

    private void CarBrake( Transform tire, RaycastHit tireRay)
    {
        if (carControlScript.isCarBraking)
        {
//            Debug.LogWarning(carControlScript.isCarBraking);

            carControlScript.BrakingControl(tireMass, tire, tireRay);
        }
    }

    private void CarAccel(Transform tire, RaycastHit tireRay)
    {
        Vector3 accelDir = carTransform.forward;

        float carCurrentSpeed = Vector3.Dot(carTransform.forward, carRigidBody.linearVelocity);

        if (carCurrentSpeed > 0.0f && carControlScript.IsCarMoveBackwardPressed())
        {
           // Debug.LogWarning("CAR IS BRAKING!!");
            //carControlScript.BrakingControl(tireMass, tire, tireRay);
            carControlScript.isCarBraking = true;
        }

        if (carCurrentSpeed < 0.0f && carControlScript.IsCarMoveForwardPressed())
        {
            //carControlScript.BrakingControl(tireMass, tire, tireRay);
            carControlScript.isCarBraking = true;
        }


        // Accelerating
        if (AccelInput() > 0.0f && carControlScript.IsCarMoveForwardPressed()) 
        {
            // Forward speed of the car
            float carSpeed = Vector3.Dot(carTransform.forward, carRigidBody.linearVelocity);

            float normalizedSpeed = Mathf.Clamp01(Mathf.Abs(carSpeed)/carTopSpeed);

            if (carSpeed < carTopSpeed)
            {
                // available torque
                float availableTorque = powerCurve.Evaluate(normalizedSpeed) * AccelInput();

                carRigidBody.AddForceAtPosition(accelDir * availableTorque, tire.position);
            }
        }
        // Decellerating
        else if (AccelInput() < 0.0f && carControlScript.IsCarMoveBackwardPressed())
        {
            //  Debug.Log(carRigidBody.linearVelocity.magnitude);
            float carSpeed = Vector3.Dot(-carTransform.forward, carRigidBody.linearVelocity);

            float normalizedSpeed = Mathf.Clamp01(Mathf.Abs(carSpeed) / carTopSpeed);

            if (carSpeed < carTopSpeed)
            {
                // available torque
                float availableTorque = powerCurve.Evaluate(normalizedSpeed) * AccelInput();

                carRigidBody.AddForceAtPosition(accelDir * availableTorque, tire.position);
            }
        }

        // Brake
        if (carControlScript.IsCarBrakingPressed())
        {
            carControlScript.isCarBraking = true;
        }

        // Free movement?
        if (AccelInput() == 0.0f)
        {
            CarDeccel(tire, tireRay);
        }
    }

    private void CheckOnGroundBrakingTires(Transform tire)
    {
        Ray ray = new Ray(tire.position, -tire.up);
        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.green);
        RaycastHit tireRay;

        if (Physics.Raycast(ray, out tireRay, rayDistance))
        {
            CarBrake(tire, tireRay);
        }
    }

    private void CheckCarUpsideDown()
    {
        // Check the angle between car's up vector and world up
        float uprightDot = Vector3.Dot(transform.up, Vector3.up);

        // uprightDot ranges from -1 (upside down) to 1 (upright)
        // If it's less than 0.5, the car is tilted more than 60 degrees
        bool carIsFlipped = uprightDot < 0.5f;

        if (carIsFlipped && carControlScript.FlipCarPressed())
        {
            FlipCar();
            Debug.Log($"Car flipped! Upright dot: {uprightDot}");
        }

        // Optional: Visual debug
        Debug.DrawRay(transform.position, transform.up * 3f, carIsFlipped ? Color.red : Color.green);
    }

    private void RotateTireVisual(Transform tire)
    {
        Transform visualMesh = tire.GetChild(0);

        Vector3 vel = carRigidBody.GetPointVelocity(tire.position);
        float forwardSpeed = Vector3.Dot(tire.forward, vel);
        float rotationSpeed = (forwardSpeed / (2 * Mathf.PI * tireRadius)) * 360f;

        // Rotate the child mesh
        visualMesh.Rotate(rotationSpeed * Time.deltaTime, 0, 0, Space.Self);
    }


    private void FlipCar()
    {
        // Stop all movement
        carRigidBody.linearVelocity = Vector3.zero;
        carRigidBody.angularVelocity = Vector3.zero;

        // Move car up slightly
        transform.position += Vector3.up * 2f; // Adjust height as needed

        // Keep the car's forward direction, but make it upright
        Vector3 forwardDirection = transform.forward;
        forwardDirection.y = 0; // Flatten to horizontal plane

        if (forwardDirection != Vector3.zero) // Avoid errors if exactly vertical
        {
            transform.rotation = Quaternion.LookRotation(forwardDirection, Vector3.up);
        }
        else
        {
            transform.rotation = Quaternion.identity;
        }
    }

    private void PlayVFX()
    {

        Vector3 velocity = carRigidBody.linearVelocity;

        Vector3 forward = transform.forward;
        forward.y = 0;

        driftAngle = Vector3.Angle(forward, velocity);

        // Ignore vertical component
        velocity.y = 0;

        isDrifting = driftAngle > minAngleForDrift;


        if (isDrifting && carControlScript.isCarOnGround && velocity.magnitude > minSpeedForDrift)
        {
            ToggleTyreMarkEmitter(true);
            ToggleSmokeParticle(true);
            ToggleSkidSound(true);
        }
        else
        {
            ToggleTyreMarkEmitter(false);
            ToggleSmokeParticle(false);
            ToggleSkidSound(false);
        }
    }

    private void ToggleTyreMarkEmitter(bool toggle)
    {
        foreach (TrailRenderer T in tyreMarks)
        {
            T.emitting = toggle;
        }
    }

    private void ToggleSmokeParticle(bool toggle)
    {
        foreach (ParticleSystem P in tyreSmokes)
        {
            if (toggle)
            {
                P.Play();   
            }
            else
            {
                P.Stop();
            }
        }
    }

}
