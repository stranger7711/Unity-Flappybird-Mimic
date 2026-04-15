using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Entity : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected StateMachine statemachine;
    [SerializeField] protected EntityPhysics entityPhysics;
    [SerializeField] protected BoxCollider2D hurtBox;

    //public event Action OnFlipped;

    public bool isFacingRight = true; //Default right
    public bool isGrounded { get; private set; }
    public int facingDirection { get; private set; } = 1;
    protected virtual void Awake()
    {
        statemachine = new StateMachine();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        entityPhysics = new EntityPhysics();

    }


    public void TogglePhysics(bool toggle)
    {

    }

    private void FixedUpdate()
    {
        statemachine.UpdateActiveState();
        SnapPOS();
        entityPhysics.position = this.transform.position;

    }

    private void SnapPOS()
    {
        float snappedX = Mathf.Round(this.transform.position.x * 100f) / 100f;
        float snappedY = Mathf.Round(this.transform.position.y * 100f) / 100f;

        this.transform.position = new Vector3(snappedX, snappedY, 0);
    }

    //public bool CheckGrounded()
    //{
    //    // Cast a small box at the feet
    //    RaycastHit2D hit = Physics2D.BoxCast(
    //        transform.position,
    //        new Vector2(pushBox.size.x, 0.1f),
    //        0f,
    //        Vector2.down,
    //        0.1f,
    //        LayerMask.GetMask("Environment")
    //    );

    //    return hit.collider != null;
    //}

    //public void Move(int x, int y)
    //{
    //    Debug.Log("Move Called");
    //    float distance = x / 100f;
    //    Vector2 pushBoxDirection = x > 0 ? Vector2.right : Vector2.left;  // calculate the direction of the push box based on move direction
    //    RaycastHit2D hit = Physics2D.BoxCast(
    //    transform.position,
    //    pushBox.size,
    //    0f,
    //    pushBoxDirection,
    //    Mathf.Abs(distance),
    //    LayerMask.GetMask("Environment")
    //    );

    //    if (hit.collider == null)
    //    {
    //        Debug.Log("No wall detected, moving normally.");
    //        // Path is clear, move normally
    //        this.transform.Translate(Vector3.right * distance);
    //        entityPhysics.SetVelocityFromMove(x, y);
    //    }
    //    else if (!hit.collider.isTrigger)
    //    {
    //        // There's a wall! Move exactly up to the wall, but no further
    //        float spaceToWall = hit.distance;
    //        this.transform.Translate(Vector2.right * spaceToWall);
    //    }


    //    //HandleFlipSprite(x);
    //}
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

}
