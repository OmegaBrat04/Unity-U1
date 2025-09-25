using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GanarNivel : MonoBehaviour
{
    
    public TextMeshProUGUI mensaje;
    public string nombreEscena;
    void OnCollisionEnter2D(Collision2D collision){
        if(collision.gameObject.CompareTag("Victoria")){
            Debug.Log("¡Has ganado!");
            
            mensaje.gameObject.SetActive(true);
            mensaje.text="Ganaste";
            SceneManager.LoadScene(nombreEscena);
            Destroy(gameObject);
        }
    }
}
