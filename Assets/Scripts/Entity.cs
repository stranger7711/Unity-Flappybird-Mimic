using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Entity : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected StateMachine statemachine;
    [SerializeField] public FrameAnimator frameAnimator;
    [SerializeField] protected BoxCollider2D hurtBox;
    [SerializeField] protected BoxCollider2D pushBox;
    [SerializeField] public Rigidbody2D rb2d;
    [SerializeField] public LayerMask whatIsGround;
    [SerializeField] protected float groundCheckDistance = 0.1f;

    public bool groundDetected { get; private set; }

    //public event Action OnFlipped;

    public bool isFacingRight = true; //Default right
    public bool isGrounded { get; private set; }
    public int facingDirection { get; private set; } = 1;
    protected virtual void Awake()
    {
        statemachine = new StateMachine();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        rb2d = GetComponent<Rigidbody2D>();
    }

    public void HandleFlipSprite(float xVelocity)
    {
        if (xVelocity > 0 && isFacingRight == false)
        {
            flipSprite();
        }
        else if (xVelocity < 0 && isFacingRight == true)
        {
            flipSprite();

        }
    }

    public void flipSprite()
    {

        transform.Rotate(0, 180, 0);
        isFacingRight = !isFacingRight;
        facingDirection = facingDirection * -1;

        //OnFlipped?.Invoke();
    }

    public void SetVelocity(float xVelocity, float yVelocity)
    {

        rb2d.linearVelocity = new Vector2(xVelocity, yVelocity);

    }

    private void HandleCollisionDetection()
    {
        groundDetected = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    private void OnEnable()
    {
        TickClock.OnTick += statemachine.UpdateActiveState;
        TickClock.OnTick += HandleCollisionDetection;
    }
    private void OnDisable()
    {
        TickClock.OnTick -= statemachine.UpdateActiveState;
        TickClock.OnTick -= HandleCollisionDetection;
    }
}