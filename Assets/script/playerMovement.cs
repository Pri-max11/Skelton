using UnityEngine;
using System.Collections;
public class playerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    private Animator anim;
    private bool isDead = false;

    private bool facingRight = true; // default facing right

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (isDead) return;
        // Get input (WASD / Arrow Keys)
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput.Normalize();

        // Handle flipping
        if (moveInput.x > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput.x < 0 && facingRight)
        {
            Flip();
        }
        anim.SetFloat("Speed", moveInput.sqrMagnitude);
        if (Input.GetKeyDown(KeyCode.Space))  // replace with your attack key
        {
            anim.SetTrigger("Attack");  // trigger the attack animation
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    void Flip()
    {
        facingRight = !facingRight;

        // Multiply X scale by -1 (mirror the whole prefab)
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
    public void Die()
    {
        isDead = true;
        anim.SetBool("isDead", true);
        rb.velocity = Vector2.zero; // freeze immediately
        rb.angularVelocity = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
    }
    public IEnumerator SizePowerUp(float duration)
{
    transform.localScale *= 2f;  // double size
    yield return new WaitForSeconds(duration);
    transform.localScale /= 2f;  // back to normal
}
}
