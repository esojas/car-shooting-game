using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CarControl : MonoBehaviour
{
    [SerializeField] private Rigidbody carRigidBody;
    [SerializeField] private Transform carTransform;
    [SerializeField] private CarSettings carSettingsScript;
    [SerializeField] private PauseMenu_Script pauseMenu_Script;

    public Transform[] steeringWheels;
    public float maxSteerAngle = 50f;
    public float steerSpeed = 12f;

    public Transform[] brakingWheels;
    private float brakeForce = 0f;
    public bool isCarBraking = false;
    public bool isCarOnGround = false;

    private Dictionary<Transform, Quaternion> initialWheelRotations = new Dictionary<Transform, Quaternion>();
    private float currentSteerAngle = 0f;

    private bool wasSpacePressedLastFrame = false;
    private bool isPauseMenuToggle = false;
    public bool isPauseMenuVisible = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        carSettingsScript = GetComponent<CarSettings>();

        if (carSettingsScript == null)
        {
            Debug.LogError("carSettingScript isnt found!");
        }

        foreach (var wheels in steeringWheels)
        {
            initialWheelRotations[wheels] = wheels.localRotation;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (carRigidBody == null)
        {
            return;
        }

        SteeringDirection();
        PauseMenuControl();
    }

    public bool FlipCarPressed()
    {
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            return true;    
        }
        return false;
    }

    public bool IsPauseMenuPressed()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPauseMenuToggle = !isPauseMenuToggle;
            return true;
        }
        return false;
    }

    public bool IsCarMoveForwardPressed()
    {
        if (Input.GetKeyUp(KeyCode.W))
        {
            return false;
        }
        if (Input.GetKey(KeyCode.W))
        {
            return true;
        }
        return false;
    }

    public bool IsCarDashPressed()
    {
        // Only allow jump if we're on the ground AND space was NOT pressed last frame
        if (Input.GetKey(KeyCode.Space) && isCarOnGround && !wasSpacePressedLastFrame)
        {
            wasSpacePressedLastFrame = true;  // remember that we already jumped this press
            return true;
        }

        // Update the "was pressed last frame" state
        if (!Input.GetKey(KeyCode.Space))
        {
            wasSpacePressedLastFrame = false;  // reset when key is released
        }

        return false;
    }

    public bool IsCarBrakingPressed()
    {
        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            return false;
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            Debug.Log("LEFT CONTROL IS PRESSED");
            return true;
        }
        return false;
    }

    public bool IsCarMoveBackwardPressed()
    {
        if (Input.GetKeyUp(KeyCode.S))
        {
            return false;
        }
        if (Input.GetKey(KeyCode.S))
        {
            return true;
        }
        return false;
    }

    public void PauseMenuControl()
    {
        IsPauseMenuPressed();
        if (isPauseMenuToggle)
        {
            pauseMenu_Script.EnablePauseMenu();
            isPauseMenuVisible = true;
        }
        else
        {
            pauseMenu_Script.DisablePauseMenu();
            isPauseMenuVisible = false;
        }
    }

    public void BrakingControl(float tireMass, Transform tire, RaycastHit tireRay)
    { 
        Vector3 steeringDir = carTransform.forward;

        Vector3 tireWorldVel = carRigidBody.GetPointVelocity(tire.position);

        float carCurrentSpeed = Vector3.Dot(carTransform.forward, carRigidBody.linearVelocity);

        bool manualBrake = IsCarBrakingPressed();
        bool directionalBrake = (carCurrentSpeed > 0.0f && IsCarMoveBackwardPressed()) || (carCurrentSpeed < 0.0f && IsCarMoveForwardPressed());

        bool shouldBrake = manualBrake || directionalBrake;

//        Debug.LogError(tireWorldVel.magnitude);

        if (shouldBrake && tireWorldVel.magnitude > 0)
        {
            brakeForce += 0.01f * Time.fixedDeltaTime;
            //Debug.Log("the brake force is " + brakeForce);
        }
        else
        {
            brakeForce = 0.0f;
            isCarBraking = false;
        }

        float steeringVel = Vector3.Dot(steeringDir, tireWorldVel);

        float desiredVelChange = -steeringVel * brakeForce;

        float desiredAccel = desiredVelChange / Time.deltaTime;

        carRigidBody.AddForceAtPosition(steeringDir * tireMass * desiredAccel, tire.position);
    }

    private void SteeringDirection()
    {
        // decide target based on input (you can change to Input.GetAxis for analog)
        float targetAngle = 0f;
        if (Input.GetKey(KeyCode.A)) targetAngle = -maxSteerAngle;
        else if (Input.GetKey(KeyCode.D)) targetAngle = maxSteerAngle;
        // otherwise targetAngle remains 0 (center)

        currentSteerAngle = Mathf.MoveTowardsAngle(currentSteerAngle, targetAngle, steerSpeed * Time.deltaTime);

        // apply to each steering wheel while preserving the wheel's other rotations (e.g. spin)
        foreach (var wheel in steeringWheels)
        {

            Quaternion baseRotation = initialWheelRotations[wheel];

            // Create the steering rotation
            Quaternion steerRotation = Quaternion.Euler(0, currentSteerAngle, 0);

            // Apply steering ON TOP OF the original rotation
            wheel.localRotation = baseRotation * steerRotation;

        }
    }

    public Transform[] BrakingWheels()
    {
        return brakingWheels;
    }
}
