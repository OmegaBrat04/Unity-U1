using UnityEngine;

public class BoostVelocidad : MonoBehaviour
{

    public float MultiplicadordeVelocidad = 2f;
    public float duracion = 5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Mover2D mover = other.GetComponent<Mover2D>();
            if (mover != null)
            {
                mover.ActivarBoost(MultiplicadordeVelocidad, duracion);
                Destroy(gameObject);
            }
        }
    }
    
}
