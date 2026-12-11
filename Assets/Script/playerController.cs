

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rd;

    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    private Animator animator;
    private bool isGrounded;
    private bool facingRight = false;

    // Start se llama una vez antes del primer Update
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();
    }

    // Update se llama una vez por frame
    void Update()
    {
        // Movimiento horizontal
        float move = Input.GetAxis("Horizontal");

        float speedAnimation = Mathf.Abs(move);

        animator.SetFloat("Speed", speedAnimation);

        rd.linearVelocity = new Vector2(move * moveSpeed, rd.linearVelocity.y);

                if (move > 0 && facingRight)
        {
            Flip();
        }
        else if (move < 0 && !facingRight)
        {
            Flip();
        }


        // Salto: solo si está tocando el suelo
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rd.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    // Cuando el personaje toca la plataforma
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    // Cuando el personaje deja de tocar la plataforma
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
