using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] LayerMask groundLayer;
    [SerializeField] GameObject explosionEffect;
    [SerializeField] float speed = 15f;
    [SerializeField] float jumpForce = 8f;

    private Rigidbody2D playerRigidbody;
    private CircleCollider2D circleCollider2D;
    private float horizontalMovement;
    private float speedForce = 3f;

    private const string SHARP = "Sharp";
    private const string BLADE = "Blade";

    private const string HOT = "Hot";
    private const string ILLUSORY = "Illusory";
    private const string COLLECTIBLE = "Collectible";

    private void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        circleCollider2D = GetComponent<CircleCollider2D>();
    }

    private void FixedUpdate()
    {
        if (IsGrounded())
        {
            MaintainSpeed();
            ApplyGroundForce();
        }
        else
        {
            ApplyAirControl();
        }
    }

    private void MaintainSpeed()
    {
        float currentSpeed = Mathf.Abs(playerRigidbody.linearVelocity.x);
        float targetSpeed = 10f;

        if (currentSpeed < targetSpeed)
        {
            speed = targetSpeed;
        }
        else
        {
            speed = 0;
        }
    }

    private void ApplyGroundForce()
    {
        playerRigidbody.AddForce(horizontalMovement * speed * speedForce * Vector2.right);
    }

    private void ApplyAirControl()
    {
        float airControlForce = speed;
        float maxAirSpeed = 8f;

        playerRigidbody.AddForce(horizontalMovement * airControlForce * Vector2.right);

        Vector2 clampedVelocity = playerRigidbody.linearVelocity;
        clampedVelocity.x = Mathf.Clamp(clampedVelocity.x, -maxAirSpeed, maxAirSpeed);
        playerRigidbody.linearVelocity = clampedVelocity;
    }

    private bool IsGrounded()
    {
        return Physics2D.CircleCast(circleCollider2D.bounds.center, circleCollider2D.radius, Vector2.down, 0.4f, groundLayer);
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded())
        {
            playerRigidbody.linearVelocity = new(playerRigidbody.linearVelocity.x, jumpForce);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag(SHARP) || collider.gameObject.CompareTag(BLADE) || collider.gameObject.CompareTag(HOT))
        {
            Destroy(gameObject);
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        if (collider.gameObject.CompareTag(ILLUSORY))
        {
            Destroy(collider.gameObject);
        }

        if (collider.gameObject.CompareTag(COLLECTIBLE))
        {
            Destroy(collider.gameObject);
        }
    }
}
