
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rd;

    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    private bool isGrounded;
    private Animator animator;
    private bool facinRight = true;

    // Start se ejecuta una vez al iniciar el juego
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update se ejecuta en cada frame
    void Update()
    {
        float move = Input.GetAxis("Horizontal");
        float SpeedAnimation = Mathf.Abs(move);
        animator.SetFloat("Speed",SpeedAnimation);

        // Movimiento horizontal
        rd.linearVelocity = new Vector2(move * moveSpeed, rd.linearVelocity.y);


        if(move>0 && !facinRight){
            flip();
        }else if(move< 0 && facinRight){
            flip();
        }


        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rd.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            animator.SetBool("Jump",true);
        }
    }

    // Detectar cuando el jugador toca el suelo
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            isGrounded = true;
            animator.SetBool("Jump", false);
        }
    }
    void OnCollisionExit2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Suelo")){
            isGrounded = false;
        }
    }

    void flip(){
        facinRight = ! facinRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}

