using UnityEngine;

public class GroundCheck
{
    private bool isGrounded;
    public bool IsGrounded => isGrounded;

    private LayerMask isGroundLayer;
    private Collider2D collider;
    private float groundCheck_r;
    private Rigidbody2D rb;

    private Vector2 playerFeet_pos => new Vector2(collider.bounds.min.x + collider.bounds.extents.x, collider.bounds.min.y);
    public GroundCheck(LayerMask isGroundLayer, Collider2D collider, Rigidbody2D rb, ref float groundCheck_r)
    {
        this.isGroundLayer = isGroundLayer;
        this.collider = collider;
        this.rb = rb;
        this.groundCheck_r = groundCheck_r;
    }

    public bool CheckIsGrounded()
    {
        Vector2 boxCenter = new Vector2(collider.bounds.center.x, collider.bounds.min.y);

        // (0.95f) thinner so hugging a wall doesn't accidentally trigger the ground check
        Vector2 boxSize = new Vector2(collider.bounds.size.x * 0.95f, groundCheck_r * 2f);

        if (!isGrounded && rb.linearVelocityY <= 0)
        {
            isGrounded = Physics2D.OverlapBox(boxCenter, boxSize, 0f, isGroundLayer);
        }
        else if (isGrounded)
        {
            isGrounded = Physics2D.OverlapBox(boxCenter, boxSize, 0f, isGroundLayer);
        }

        return isGrounded;
    }

}
