
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 2f;
    private bool movingRight = true;

    [Header("Detectores")]
    public Transform groundCheck;
    public float groundDistance = 0.8f;
    public float forwardOffset = 0.4f;

    [Header("Deteccion de paredes")]
    public float wallDistance = 0.15f;

    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Collider2D enemyCollider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (rb == null || enemyCollider == null)
            return;

        Vector2 direction = movingRight
            ? Vector2.right
            : Vector2.left;

        // DETECTAR PAREDES
        Vector2 wallOrigin = new Vector2(
            enemyCollider.bounds.center.x,
            enemyCollider.bounds.center.y
        );

        RaycastHit2D wallInfo = Physics2D.Raycast(
            wallOrigin,
            direction,
            enemyCollider.bounds.extents.x + wallDistance,
            groundLayer
        );

        if (wallInfo.collider != null)
        {
            Flip();
            direction = movingRight ? Vector2.right : Vector2.left;
        }

        // DETECTAR PRECIPICIOS
        if (groundCheck != null)
        {
            Vector2 groundOrigin = (Vector2)groundCheck.position
                                   + direction * forwardOffset;

            RaycastHit2D groundInfo = Physics2D.Raycast(
                groundOrigin,
                Vector2.down,
                groundDistance,
                groundLayer
            );

            if (groundInfo.collider == null)
            {
                Flip();
            }

            Debug.DrawRay(
                groundOrigin,
                Vector2.down * groundDistance,
                Color.red
            );
        }

        // MOVIMIENTO
        float movement = movingRight ? speed : -speed;

        rb.linearVelocity = new Vector2(
            movement,
            rb.linearVelocity.y
        );

        Debug.DrawRay(
            wallOrigin,
            direction * (enemyCollider.bounds.extents.x + wallDistance),
            Color.yellow
        );
    }

    void Flip()
    {
        movingRight = !movingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawRay(
                groundCheck.position,
                Vector2.down * groundDistance
            );
        }

        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
        {
            Gizmos.color = Color.yellow;

            Vector2 origin = col.bounds.center;

            Vector2 direction = movingRight
                ? Vector2.right
                : Vector2.left;

            Gizmos.DrawRay(
                origin,
                direction * (col.bounds.extents.x + wallDistance)
            );
        }
    }
}


