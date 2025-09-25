using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class Mover2D : MonoBehaviour
{
    public float velocidad = 5f;
    private Rigidbody2D rb;
    private Animator animator;

    private float velocidadBase;
    private float MultiplicadordeVelocidad = 1f;
    private float boostTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {

        if (boostTimer > 0)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0)
            {
                MultiplicadordeVelocidad = 1f;
            }
        }

        float movX = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(movX * velocidad * MultiplicadordeVelocidad, rb.linearVelocity.y);

        float speed = Mathf.Abs(rb.linearVelocity.x);
        animator.SetFloat("Speed", speed);

        if (movX > 0)
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x), transform.localScale.y);
        else if (movX < 0)
            transform.localScale = new Vector2(-Mathf.Abs(transform.localScale.x), transform.localScale.y);
    }

    public void ActivarBoost(float mult, float duracion)
    {
        MultiplicadordeVelocidad = mult;
        boostTimer = duracion;
    }
}
