using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity
{
    //[SerializeField]private InputManager inputManager;
    //[SerializeField] private PlayerMovement movement;

    [SerializeField] public PlayerInput playerInput;
    public Vector2 movementInput;
    
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveForwardState moveForwardState { get; private set; }
    public PlayerMoveBackwardState moveBackwardState { get; private set; }
    public PlayerNeutralJumpState neutralJumpState { get; private set; }
    public PlayerForwardJumpState forwardJumpState { get; private set; }
    public PlayerBackwardJumpState backwardJumpState { get; private set; }

    public FrameDataList jumpframeDataList;
    public FrameDataList attackFrameDataList;
    public FrameDataList idleFrameDataList;
    public FrameDataList moveForwardFrameDataList; 
    public FrameDataList moveBackwardFrameDataList;
    public FrameDataList neutralJumpFrameDataList;
    public FrameDataList forwardJumpFrameDataList;
    public FrameDataList backwardJumpFrameDataList;

    protected override void Awake()
    {
        base.Awake();
        playerInput = new PlayerInput();
        idleState = new PlayerIdleState(this, statemachine, idleFrameDataList, spriteRenderer);
        moveBackwardState = new PlayerMoveBackwardState(this, statemachine, moveBackwardFrameDataList, spriteRenderer);
        moveForwardState = new PlayerMoveForwardState(this, statemachine, moveForwardFrameDataList, spriteRenderer);
        neutralJumpState = new PlayerNeutralJumpState(this, statemachine, neutralJumpFrameDataList, spriteRenderer);
        forwardJumpState = new PlayerForwardJumpState(this, statemachine, forwardJumpFrameDataList, spriteRenderer);
        backwardJumpState = new PlayerBackwardJumpState(this, statemachine, backwardJumpFrameDataList, spriteRenderer);

        statemachine.InitializeState(idleState);
    }

    private void OnEnable()
    {
        playerInput.Enable();

        playerInput.Player.Movement.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        playerInput.Player.Movement.canceled += ctx => movementInput = Vector2.zero;
        movementInput.x = Mathf.RoundToInt(movementInput.x);
        movementInput.y = Mathf.RoundToInt(movementInput.y);
    }

    private void OnDisable()
    {
        playerInput.Disable();
    }

}
