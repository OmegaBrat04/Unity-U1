using UnityEngine;
public class BirdController : MonoBehaviour
{
 public float fuerzaSalto = 6f;
 private Rigidbody2D rb;
 private bool vivo = true;
 void Start()
 {
 rb = GetComponent<Rigidbody2D>();
 }
 void Update()
 {
 if (!vivo) return;
 if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
 rb.linearVelocity = new Vector2(0, fuerzaSalto);
 }
 void OnCollisionEnter2D(Collision2D col)
 {
 GameManager.Instance.GameOver();
 vivo = false;
 }
}