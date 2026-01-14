using Unity.AI.Navigation.Samples;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    private Animator animator;
    private PlayerInput inputActions;
    private Vector2 movementInput;
    private bool runPressed;
    private Vector3 desiredMoveDirection;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        inputActions = new PlayerInput();
        inputActions.Player.Move.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => movementInput = Vector2.zero;
        inputActions.Player.Run.performed += ctx => runPressed = runPressed = ctx.ReadValueAsButton();
        inputActions.Player.Run.canceled += ctx => runPressed = false;
    }
    private void OnEnable()
    {
        inputActions.Player.Enable();
    }
    private void OnDisable() => inputActions.Player.Disable();
    private void Update()
    {
        UpdateMovementDirection();
        UpdateAnimator();
        UpdateRotation();
    }
    //Movement logic
    void UpdateMovementDirection()
    {
        Vector3 inputDir = new Vector3(movementInput.x, 0, movementInput.y);
        desiredMoveDirection = inputDir.magnitude > 0.01f ? inputDir.normalized : Vector3.zero;
    }
    //Animator
    void UpdateAnimator()
    {
        float targetSpeed = 0f;
        if (desiredMoveDirection.magnitude >0)
        {
            targetSpeed = runPressed ? runSpeed : walkSpeed;
        }
        animator.SetFloat("Speed", targetSpeed, 0.15f, Time.deltaTime);
       //animator.SetBool("IsMoving", desiredMoveDirection.magnitude > 0.01f);
    }
    void UpdateRotation()
    {
        if (desiredMoveDirection == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(desiredMoveDirection);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSpeed
        );
    }
  
    //Root Motion
    void OnAnimatorMove()
    {
        if (animator == null) return;
        Vector3 delta = animator.deltaPosition;
        transform.position += delta;
    }




}
