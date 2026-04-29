using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity
{
    [SerializeField] public PlayerInput playerInput;

    public Vector2 movementInput;

    [Header("Movement Details")]
    public float moveForwardSpeed = 5f;
    public float moveBackwardSpeed = 3f;
    public float jumpForce = 10f;


    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveForwardState moveForwardState { get; private set; }
    public PlayerMoveBackwardState moveBackwardState { get; private set; }
    public PlayerNeutralJumpState neutralJumpState { get; private set; }
    public PlayerForwardJumpState forwardJumpState { get; private set; }
    public PlayerBackwardJumpState backwardJumpState { get; private set; }
    public PlayerFallState fallState { get; private set; }

    public FrameDataList jumpframeDataList;
    public FrameDataList attackFrameDataList;
    public FrameDataList idleFrameDataList;
    public FrameDataList moveForwardFrameDataList; 
    public FrameDataList moveBackwardFrameDataList;
    public FrameDataList neutralJumpFrameDataList;
    public FrameDataList forwardJumpFrameDataList;
    public FrameDataList backwardJumpFrameDataList;
    public FrameDataList fallFrameDataList;

    protected override void Awake()
    {
        base.Awake();
        playerInput = new PlayerInput();
        idleState = new PlayerIdleState(this, statemachine, idleFrameDataList,);
        moveBackwardState = new PlayerMoveBackwardState(this, statemachine, moveBackwardFrameDataList);
        moveForwardState = new PlayerMoveForwardState(this, statemachine, moveForwardFrameDataList);
        neutralJumpState = new PlayerNeutralJumpState(this, statemachine, neutralJumpFrameDataList);
        forwardJumpState = new PlayerForwardJumpState(this, statemachine, forwardJumpFrameDataList);
        backwardJumpState = new PlayerBackwardJumpState(this, statemachine, backwardJumpFrameDataList);
        fallState = new PlayerFallState(this, statemachine, fallFrameDataList);

        statemachine.InitializeState(idleState);
    }

    private void OnEnable()
    {
        playerInput.Enable();

        playerInput.Player.Movement.performed += ctx => movementInput = new Vector2(Mathf.RoundToInt(ctx.ReadValue<Vector2>().x), Mathf.RoundToInt(ctx.ReadValue<Vector2>().y));
        playerInput.Player.Movement.canceled += ctx => movementInput = Vector2.zero;

    }

    private void OnDisable()
    {
        playerInput.Disable();
    }


}
