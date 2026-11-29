using System;
using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    public float walkSpeed = 4.5f;
    public float jumpVelocity = 4f;
    public float mouseSensitivity = 2.5f;
    //public bool playIntroAnimation = false;
    //public bool playWakeAnimation = false;

    [Range(0, 1)] public float crouchSpeedMultiplier = 0.4f;
    [Range(0, 1)] public float crouchHeightMultiplier = 0.5f;

    [HideInInspector]
    public float targetFov;
    private float defaultFov;

    /// <summary>
    /// The current maximum movement speed of the player. This changes depending 
    /// on whether the player is crouching or not.
    /// </summary>
    private float maxSpeed;

    private float defaultBodyHeight;
    private float defaultHeadHeight;

    private Vector3 velocity;
    private float xRotation;
    private bool crouching;
    private bool dashed;
    private bool canDash = true;
    Vector3 dashVelocity = Vector3.zero;
    public float dashSpeed = 10f;
    public float dashRechargeTime = 2f;

    private bool inputEnabled = true;

    private CharacterController controller;
    private Transform head;

    private new Camera camera;
    public float gravity = -9.81f;
    public int jumps = 2;
    public int health = 6;
    private Quaternion targetCameraOrientation = Quaternion.Euler(0, 0, 0);
    private GuiManager guiManager;

    // Headbobbing variables
    public float bobFrequency = 5f;
    public float bobStrength = 5f;

    void Start()
    {
        guiManager = FindObjectOfType<GuiManager>();
        controller = GetComponent<CharacterController>();
        head = gameObject.transform.Find("Head");

        camera = GetComponentInChildren<Camera>();
        defaultFov = camera.fieldOfView;
        targetFov = defaultFov;

        defaultBodyHeight = controller.height;
        defaultHeadHeight = head.localPosition.y;
        maxSpeed = walkSpeed;

        Cursor.lockState = CursorLockMode.Locked;
        guiManager.SetHealth(health);
    }
    
    void Update()
    {
        HandleGravity();
        if (inputEnabled) HandleInput();
        HandleCrouch();

        camera.fieldOfView = Mathf.Lerp(
            camera.fieldOfView, 
            targetFov, 
            Time.deltaTime * 10f
        );

        camera.transform.localRotation = Quaternion.Lerp(
            camera.transform.localRotation, 
            targetCameraOrientation,
            Time.deltaTime * 10f
        );

        controller.Move(velocity * Time.deltaTime);
    }

    void HandleInput()
    {   
        crouching = Input.GetButton("Crouch");
        dashed = Input.GetButtonDown("Dash");
        HandleMovement();
        HandleRotation();
    }

    void HandleMovement() 
    {
        Vector3 movement = new Vector3(
            Input.GetAxis("Horizontal"),
            0,
            Input.GetAxis("Vertical")
        );
        // Camera leaning on strafe
        targetCameraOrientation = Quaternion.Euler(
            0,
            0,
            -Input.GetAxis("Horizontal") * 4
        );

        //Headbobbing
        float bobAmount = bobStrength * Mathf.Sin(Time.time * bobFrequency);

        camera.transform.localPosition = new Vector3(
            0,
            bobAmount,
            0
        );

        // Stop the player from moving faster diagonally.
        movement = Vector3.ClampMagnitude(movement, 1);
        
        movement = transform.TransformDirection(movement);
        movement *= maxSpeed;

        // Assign the movement values to the player velocity.
        velocity.x = movement.x;
        velocity.z = movement.z;
        HandleDash();
        if (controller.isGrounded) {
            jumps = 2;
        } 
        if (Input.GetButtonDown("Jump") && jumps > 0) 
        {
            jumps -= 1;
            velocity.y = jumpVelocity;
        }
    }

    void HandleRotation() 
    {
        float mouseDeltaX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseDeltaY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        
        xRotation = Mathf.Clamp(xRotation - mouseDeltaY, -90f, 90f);
        head.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        
        transform.Rotate(Vector3.up * mouseDeltaX);
    }
    
    void HandleCrouch() 
    {
        float targetHeadHeight;

        if (crouching) 
        {
            maxSpeed = walkSpeed * crouchSpeedMultiplier;
            controller.height = defaultBodyHeight * crouchHeightMultiplier;
            targetHeadHeight = defaultHeadHeight * crouchHeightMultiplier;
        } 
        else 
        {
            maxSpeed = walkSpeed;
            controller.height = defaultBodyHeight;
            targetHeadHeight = defaultHeadHeight;
        }
        
        float headHeight = Mathf.Lerp(head.localPosition.y, targetHeadHeight, Time.deltaTime * 7f);

        head.localPosition = new Vector3(0, headHeight, 0);
        controller.center = new Vector3(0f, controller.height / 2, 0f);
    }

    void HandleGravity()
    {
        if (!controller.isGrounded) 
        {
            velocity.y += gravity * Time.deltaTime;
        } 
        else 
        {
            velocity.y = -1f;
        }
    }

    public void SetPosition(Vector3 position) {
        transform.position = position;
    }

    public void SetRotation(float yRotation, float xRotation) 
    {
        head.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
    }

    void HandleDash(){
        dashVelocity = Vector3.Lerp(dashVelocity, Vector3.zero, Time.deltaTime * 10);
        dashVelocity.y = 0f;
        if (dashed && canDash) {
            if (Input.GetAxis("Horizontal") == 0 && Input.GetAxis("Vertical") == 0){
                dashVelocity = new Vector3(0, 0, dashSpeed);
            } else {
                dashVelocity = new Vector3(
                    Input.GetAxis("Horizontal") * dashSpeed,
                    0,
                    Input.GetAxis("Vertical") * dashSpeed
                );
            }

            dashVelocity = transform.TransformDirection(dashVelocity);
            canDash = false;
            guiManager.LerpDashBar(dashRechargeTime);
            Invoke("RechargeDash", dashRechargeTime);
        }
        // controller.Move(dashVelocity * Time.deltaTime);
        
        velocity += dashVelocity;
    }

    void RechargeDash(){
        canDash = true;
        StartCoroutine(guiManager.DashBarInactive());
    }

    public void TakeDamage(int damage){
        health = Mathf.Clamp(health - damage, 0, 6);
        guiManager.SetHealth(health);
        if (health <= 0) {
            inputEnabled = false;
        }
    }
}
