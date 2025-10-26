using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private Animator animator;
    private bool isGrounded;

    private bool jumpRequest = false; // request to jump

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (animator == null)
            Debug.LogError("No Animator found on this GameObject!");

        animator.Play("Idle");
    }

    void Update()
    {
        // Check jump input every frame for instant response
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpRequest = true;
        }
    }

    void FixedUpdate()
    {
        // ----- Movement -----
        float h = Input.GetAxisRaw("Horizontal"); // Q/D on AZERTY
        float v = Input.GetAxisRaw("Vertical");   // Z/S on AZERTY

        Vector3 direction = new Vector3(h, 0f, v).normalized;

        // Move & rotate
        if (direction.magnitude > 0.1f)
        {
            rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
            transform.forward = direction;
        }

        // ----- Idle animation -----
        animator.SetFloat("Speed", direction.magnitude > 0.1f ? 1f : 0f);

        // ----- Jump -----
        if (jumpRequest)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            jumpRequest = false; // reset request
        }
    }

    // ----- Ground check -----
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
