using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 13f;
    [SerializeField] private float groundCheckDistance = 1.1f;
    [SerializeField] private LayerMask groundMask = ~0;

    private Rigidbody2D body;
    private SpriteRenderer spriteRenderer;
    private Transform visual;
    private Transform leftLeg;
    private Transform rightLeg;
    private Transform leftArm;
    private Transform rightArm;
    private bool jumpRequested;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        body.freezeRotation = true;
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        body.linearVelocity = new Vector2(horizontal * moveSpeed, body.linearVelocity.y);

        if (horizontal != 0f && visual != null)
        {
            Vector3 scale = visual.localScale;
            scale.x = Mathf.Abs(scale.x) * (horizontal < 0f ? -1f : 1f);
            visual.localScale = scale;
        }

        AnimateCharacter(horizontal);

        if (Input.GetButtonDown("Jump"))
            jumpRequested = true;
    }

    private void AnimateCharacter(float horizontal)
    {
        if (visual == null)
            return;

        bool walking = Mathf.Abs(horizontal) > 0.1f && Mathf.Abs(body.linearVelocity.y) < 0.15f;
        float swing = walking ? Mathf.Sin(Time.time * 12f) * 28f : 0f;
        if (leftLeg != null)
            leftLeg.localRotation = Quaternion.Euler(0f, 0f, swing);
        if (rightLeg != null)
            rightLeg.localRotation = Quaternion.Euler(0f, 0f, -swing);
        if (leftArm != null)
            leftArm.localRotation = Quaternion.Euler(0f, 0f, -swing * 0.65f);
        if (rightArm != null)
            rightArm.localRotation = Quaternion.Euler(0f, 0f, swing * 0.65f);

        float bounce = walking ? Mathf.Abs(Mathf.Sin(Time.time * 12f)) * 0.035f : 0f;
        visual.localPosition = new Vector3(0f, bounce, 0f);
    }

    private void FixedUpdate()
    {
        if (!jumpRequested)
            return;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundCheckDistance,
            groundMask);

        if (hit.collider != null)
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);

        jumpRequested = false;
    }

    public void ApplyRespawn(Vector3 position)
    {
        body.position = position;
        body.linearVelocity = Vector2.zero;
    }

    public void SetVisual(Transform characterVisual)
    {
        visual = characterVisual;
        leftLeg = visual.Find("Left leg");
        rightLeg = visual.Find("Right leg");
        leftArm = visual.Find("Left arm");
        rightArm = visual.Find("Right arm");
    }
}
