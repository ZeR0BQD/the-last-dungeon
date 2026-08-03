using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private IPlayerInput playerInput;
    private Vector2 movement;

    public float speed;

    private static readonly int HorizontalHash = Animator.StringToHash("Horizontal");
    private static readonly int VerticalHash = Animator.StringToHash("Vertical");
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerInput = GetComponent<IPlayerInput>();
        if (playerInput == null)
        {
            playerInput = GetComponentInParent<IPlayerInput>();
        }
    }

    private void Update()
    {
        if (playerInput != null)
        {
            movement = playerInput.Movement;
        }

        if (animator != null)
        {
            animator.SetFloat(HorizontalHash, movement.x);
            animator.SetFloat(VerticalHash, movement.y);
            animator.SetFloat(SpeedHash, movement.sqrMagnitude);
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement.normalized * speed * Time.fixedDeltaTime);
    }
}
