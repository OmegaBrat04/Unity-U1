using UnityEngine;

public class Bordes : MonoBehaviour
{
    
    void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Borde")){
            Debug.Log("¡El jugador toco un Borde!");
            Destroy(gameObject);
        }
    }
}
