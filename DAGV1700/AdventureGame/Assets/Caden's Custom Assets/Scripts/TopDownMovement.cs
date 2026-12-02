using UnityEngine;

public class TopDownMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Vector2 input;
    private Vector2 facing = Vector2.down;

    void Update()
    {
        Vector2 rawInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        input = Vector2.ClampMagnitude(rawInput, 1f);

        // Update facing only when there's input, so it stays the same while idle.
        if (rawInput != Vector2.zero)
        {
            if (Mathf.Abs(rawInput.x) > Mathf.Abs(rawInput.y))
                facing = new Vector2(Mathf.Sign(rawInput.x), 0f);
            else
                facing = new Vector2(0f, Mathf.Sign(rawInput.y));
        }

        animator.SetFloat("MoveX", facing.x);
        animator.SetFloat("MoveY", facing.y);

        bool isMoving = input.sqrMagnitude > 0.01f;
        animator.SetBool("Moving", isMoving);

        bool isFacingSide = Mathf.Abs(facing.x) > 0.5f;
        spriteRenderer.flipX = isFacingSide && facing.x < 0f;


    }

    void FixedUpdate()
    {
        rb.linearVelocity = input * speed;
    }
}


