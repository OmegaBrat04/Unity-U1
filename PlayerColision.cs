using UnityEngine;
using TMPro;

public class PlayerColision : MonoBehaviour
{
    

    void OnCollisionEnter2D(Collision2D collision){
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            Debug.Log("¡El jugador toco un enemigo!");

            // mensaje.gameObject.SetActive(true);
            // Destroy(gameObject);
            GetComponent<Vidas>().PerderVida();
        }
    }
}
