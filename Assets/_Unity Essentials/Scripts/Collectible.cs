using UnityEngine;

public class Collectible : MonoBehaviour
{

    public float rotationSpeed;
    public GameObject onCollectEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        // chequear si el objeto que colisiona tiene el tag "Player" o el componente PlayerController
        bool esJugador = other.CompareTag("Player") || other.GetComponent<PlayerController>() != null;
        
        if(esJugador) {
            // guardar posicion y rotacion antes de destruir
            Vector3 posicion = transform.position;
            Quaternion rotacion = transform.rotation;

            // instanciar el efecto de coleccion si existe
            if(onCollectEffect != null) {
                Instantiate(onCollectEffect, posicion, rotacion);
            }

            // destruir el objeto
            Destroy(gameObject);
        }

    }
}
