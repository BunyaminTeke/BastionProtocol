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

    private CharacterController characterController;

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
        HandleStamina();
        HandleMove();
    }

    void ReadInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(KeyCode.Space))
            HandleJump();

        sprintRequested = Input.GetKey(KeyCode.LeftShift);

        Vector3 charHorizontal = transform.right * horizontal;
        Vector3 charVertical = transform.forward * vertical;

        moveDirection = charHorizontal + charVertical;

        moveDirection.Normalize();
    }
    void HandleSprint()
    {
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
        if (isSprinting)
        {
            stamina -= Time.deltaTime * staminaDrainRate;

            if (stamina <= 0)
            {
                isSprinting = false;
                currentSpeed = walkSpeed;
            }
        }
        else
        {
            stamina += Time.deltaTime * staminaRecoveryRate;
        }

        stamina = Mathf.Clamp(stamina, 0f, maxStamina);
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
        if (characterController.isGrounded)
            verticalVelocity = jumpSpeed;
    }

    void HandleGravity()
    {
        verticalVelocity += Time.deltaTime * gravity;

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
    }
}
