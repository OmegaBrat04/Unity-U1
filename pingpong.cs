using UnityEngine;

public class pingpong : MonoBehaviour


{

    public float distancia = 3f;
    public float velocidad = 2f;
    private Vector2 posicionInicial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = transform.position;
        
    }

    // Update is called once per frame
    void Update()
    {
        float nuevoY = posicionInicial.y + Mathf.PingPong(Time.time * velocidad, distancia);
        transform.position = new Vector2(posicionInicial.x, nuevoY);
        
    }
}
