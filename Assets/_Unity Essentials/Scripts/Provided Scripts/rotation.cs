using UnityEngine;

public class rotation : MonoBehaviour
{
    public float velocidadRotacion = 90.0f;
    public bool rotarEnY = true;
    public bool rotarEnX = false;
    public bool rotarEnZ = false;

    void Update()
    {
        float rotacionX = rotarEnX ? velocidadRotacion * Time.deltaTime : 0;
        float rotacionY = rotarEnY ? velocidadRotacion * Time.deltaTime : 0;
        float rotacionZ = rotarEnZ ? velocidadRotacion * Time.deltaTime : 0;

        transform.Rotate(rotacionX, rotacionY, rotacionZ);
    }
}
