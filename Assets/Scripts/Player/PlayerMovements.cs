using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovements : MonoBehaviour
{
    [Header("Movements Settings")]
    [SerializeField] private float gravity = -20;
    [SerializeField] private float jumpSpeed = 7f;
    private float currentSpeed;
    private float verticalVelocity;
    private Vector3 moveDirection;



    [Header("Stamina and Sprint Settings")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 20f;
    [SerializeField] private float staminaRecoveryRate = 15f;
    [SerializeField] private float minStaminaToSprint = 25f;
    private float stamina;
    private bool sprintRequested;
    private bool isSprinting;

    public event Action<float, float> OnStaminaChanged;
    public float Stamina => stamina;
    public float MaxStamina => maxStamina;
    private CharacterController characterController;

    private bool isSprintJump;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        currentSpeed = walkSpeed;
        stamina = maxStamina;
    }

    // Update is called once per frame
    void Update()
    {
        HandleGravity();
        ReadInput();
        HandleSprint();
        HandleJump();
        HandleStamina();
        HandleMove();
    }

    void ReadInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        

        sprintRequested = Input.GetKey(KeyCode.LeftShift);

        Vector3 charHorizontal = transform.right * horizontal;
        Vector3 charVertical = transform.forward * vertical;

        moveDirection = charHorizontal + charVertical;

        moveDirection.Normalize();
    }
    void HandleSprint()
    {

        if (!characterController.isGrounded)
        {
            isSprinting = false;
            currentSpeed = isSprintJump ? sprintSpeed : walkSpeed;
            return;
        }

        isSprintJump = false;

        if (isSprinting)
        {
            if (stamina <= 0f || !sprintRequested || moveDirection.sqrMagnitude <= 0f || !characterController.isGrounded || verticalVelocity > 0f)
            {
                isSprinting = false;
            }
        }
        else
        {
            if (sprintRequested && moveDirection.sqrMagnitude > 0f && characterController.isGrounded && stamina >= minStaminaToSprint && verticalVelocity <= 0f)
            {
                isSprinting = true;
            }
        }

        if (isSprinting)
            currentSpeed = sprintSpeed;
        else
            currentSpeed = walkSpeed;

    }
    void HandleStamina()
    {
        float previousStamina = stamina;

        bool isAirborne = !characterController.isGrounded
                          || verticalVelocity > 0f;

        if (isSprinting || (isAirborne && isSprintJump))
        {
            stamina -= Time.deltaTime * staminaDrainRate;

            if (stamina <= 0f && !isAirborne)
            {
                isSprinting = false;
                currentSpeed = walkSpeed;
            }
        }
        else if (!isAirborne)
        {
            stamina += Time.deltaTime * staminaRecoveryRate;
        }

        stamina = Mathf.Clamp(stamina, 0f, maxStamina);

        if (previousStamina != stamina)
        {
            OnStaminaChanged?.Invoke(stamina, maxStamina);
        }
    }

    void HandleMove()
    {
        if (characterController == null)
            return;

        Vector3 velocity = moveDirection * currentSpeed;
        velocity.y = verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) &&
            characterController.isGrounded)
        {
            isSprintJump = isSprinting;
            verticalVelocity = jumpSpeed;
        }
    }

    void HandleGravity()
    {
        verticalVelocity += Time.deltaTime * gravity;

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
    }
}
