using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class Saltar2D : MonoBehaviour
{
    public float fuerzaSalto = 6f;
    private Rigidbody2D rb;
    private bool enSuelo = false;
    private Animator animator;
    void Start() {
        rb = GetComponent<Rigidbody2D>();
         animator = GetComponent<Animator>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo )
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        }
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("isGround", enSuelo);
    }


    void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Suelo")){
            Debug.Log("Estoy tocando el piso");
            enSuelo = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Suelo")){
            enSuelo = false;
        }
    }
    
}
