using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;

    public float forwardForce = 2000f;
    public float sidewaysForce = 500f;
    public float jumpForce = 10f;  // Add a new variable for the jump force
    public float groundCheckDistance = 0.5f;  // Distance for checking if grounded

    private bool isGrounded;  // To check if the player is grounded

    void FixedUpdate()
    {
        // Add forward force
        rb.AddForce(0, 0, forwardForce * Time.deltaTime);

        // Handle sideways movement
        if (Input.GetKey("d"))
        {
            rb.AddForce(sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }

        if (Input.GetKey("a"))
        {
            rb.AddForce(-sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }

        // Check if the player is grounded using a Raycast or Spherecast
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);

        // Handle jumping: Only allow jumping if grounded
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);  // Apply the upward jump force
        }

        // Check if the player falls below a certain Y threshold and trigger game over
        if (rb.position.y < -1f)
        {
            FindAnyObjectByType<GameManager>().EndGame();
        }
    }
}
