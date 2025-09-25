using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Vidas : MonoBehaviour
{
    public int vidas = 3;
    public GameObject iconoVidas1;
    public GameObject iconoVidas2;
    public GameObject iconoVidas3;
    public TextMeshProUGUI mensaje;
    public void PerderVida()
    {
        vidas--;
        if (vidas == 2)
        {
            iconoVidas3.SetActive(false);
        }
        if (vidas == 1)
        {
            iconoVidas2.SetActive(false);
        }
        if (vidas <= 0)
        {

            mensaje.gameObject.SetActive(true);
            Destroy(gameObject);
        }
        else
        {
            transform.position = Vector3.zero;
        }
    }
}
