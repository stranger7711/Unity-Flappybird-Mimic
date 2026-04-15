using System;
using Unity.VisualScripting;
using UnityEngine;

public class EntityPhysics : MonoBehaviour
{
    private Entity owner;
    public Vector2 position;
    [SerializeField] protected BoxCollider2D pushBox;
    public int xVelocity;
    public int yVelocity;
    public bool isEffectedByGravity;
    public bool isSimulation;
    public static int gravity = 2;
    public static int friction = 1;

    public EntityPhysics()
    {
        xVelocity = 0;
        yVelocity = 0;
        isEffectedByGravity = true;

    }

    public void ApplyGravity()
    {
        if (isEffectedByGravity)
        {
            yVelocity -= (gravity / 60);
        }
    }
    public void SetVelocityFromMove(int xMove, int yMove)
    {
        // If we moved 5 pixels this frame, our velocity is 5 pixels/frame
        xVelocity = xMove;
        yVelocity = yMove;
    }

    public Vector3 GetFrameDisplacement()
    {
        return new Vector3(xVelocity, yVelocity, 0);
    }

    public void Move(int x, int y)
    {
        Debug.Log("Move Called");
        float distance = x / 100f;
        Vector2 pushBoxDirection = x > 0 ? Vector2.right : Vector2.left;  // calculate the direction of the push box based on move direction
        RaycastHit2D hit = Physics2D.BoxCast(
        transform.position,
        pushBox.size,
        0f,
        pushBoxDirection,
        Mathf.Abs(distance),
        LayerMask.GetMask("Environment")
        );

        if (hit.collider == null)
        {
            // Path is clear, move normally
            this.transform.Translate(Vector3.right * distance,y);
            SetVelocityFromMove(x, y);
        }
        else if (!hit.collider.isTrigger)
        {
            // There's a wall! Move exactly up to the wall, but no further
            float spaceToWall = hit.distance;
            this.transform.Translate(Vector2.right * spaceToWall);
        }

    }

    public bool CheckGrounded()
    {
        // Cast a small box at the feet
        RaycastHit2D hit = Physics2D.BoxCast(
            transform.position,
            new Vector2(pushBox.size.x, 0.1f),
            0f,
            Vector2.down,
            0.1f,
            LayerMask.GetMask("Environment")
        );

        return hit.collider != null;
    }
    public void ApplyFriction()
    {
        // Only apply if we are on the ground or in a state that allows friction
        xVelocity -= friction;

        // Stop completely if moving too slow (prevents infinite micro-drifting)
        if (Mathf.Abs(xVelocity) < 0.1f) xVelocity = 0;
    }

    public void ToggleGravity()
    {
        isEffectedByGravity = !isEffectedByGravity ;
    }

    public void SetIsEffectByGravity(bool toggle)
    {
        isEffectedByGravity = toggle;
    }

    public void AddForce(int xForce, int yForce)
    {
        xVelocity += xForce;
        yVelocity += yForce;
    }

    public void ResetVelocity()
    {
        xVelocity = 0;
        yVelocity = 0;
    }

    public void FixedUpdate()
    {
        if (isSimulation)
        {
            ApplyGravity();
            ApplyFriction();
            Vector3 frameDisplacement = GetFrameDisplacement();
            Move((int)(frameDisplacement.x), (int)(frameDisplacement.y));
        }
        else
        {
            
            
        }
    }

}