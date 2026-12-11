using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rd;

    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    private bool isGrounded;

    // Start se llama una vez antes del primer Update
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
    }

    // Update se llama una vez por frame
    void Update()
    {
        // Movimiento horizontal
        float move = Input.GetAxis("Horizontal");
        rd.linearVelocity = new Vector2(move * moveSpeed, rd.linearVelocity.y);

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
}



