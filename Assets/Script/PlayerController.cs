using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    [SerializeField] float rotateSpeed;
    PlayerInputs inputAction;
    CharacterController controller;
    Animator animator;
    Vector2 movementInput;
    Vector3 currentMovement;
    Quaternion rotateDir;
    bool isRun, isWalk;

    void OnMovementActions(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
        currentMovement.x = movementInput.x;
        currentMovement.z = movementInput.y;
        isWalk = movementInput.x != 0 || movementInput.y != 0;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        inputAction = new PlayerInputs();

        inputAction.CharacterControlls.Movement.started += OnMovementActions;
        inputAction.CharacterControlls.Movement.performed += OnMovementActions;
        inputAction.CharacterControlls.Movement.canceled += OnMovementActions;

        inputAction.CharacterControlls.Run.started += OnRun;
        inputAction.CharacterControlls.Run.canceled += OnRun;
    }

    private void OnEnable()
    {
        inputAction.CharacterControlls.Enable();
    }

    private void OnDisable()
    {
        inputAction.CharacterControlls.Disable();
    }

    void PlayerRotate()
    {
        if (isWalk)
        {
            rotateDir = Quaternion.Lerp(transform.rotation,
                Quaternion.LookRotation(currentMovement),
                rotateSpeed * Time.deltaTime);
            transform.rotation = rotateDir;
        }
    }



    void OnRun(InputAction.CallbackContext context)
    {
        isRun = context.ReadValueAsButton();
    }

    void AnimationControl()
    {
        animator.SetBool("isWalk", isWalk);
        animator.SetBool("isRun", isRun);
        
    }

    private void Update()
    {
        AnimationControl();
        PlayerRotate();
    }

    private void FixedUpdate()
    {
        controller.Move(currentMovement * Time.fixedDeltaTime);
    }
}
