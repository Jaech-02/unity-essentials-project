using UnityEngine;

public class Move : MonoBehaviour
{
    public float velocidadMovimiento = 5.0f;
    public float velocidadRotacion = 100.0f;
    public float sensibilidadMouse = 2.0f;
    public float velocidadVertical = 3.0f;

    private float rotacionX = 0.0f;

    void Update()
    {
        float movimientoAdelante = Input.GetAxis("Vertical") * velocidadMovimiento * Time.deltaTime;
        transform.Translate(transform.forward * movimientoAdelante, Space.World);

        float movimientoLateral = Input.GetAxis("Horizontal") * velocidadMovimiento * Time.deltaTime;
        transform.Translate(transform.right * movimientoLateral, Space.World);

        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -90f, 90f);

        transform.Rotate(0, mouseX, 0, Space.World);
        transform.localEulerAngles = new Vector3(rotacionX, transform.localEulerAngles.y, 0);

        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.Space))
        {
            transform.Translate(0, velocidadVertical * Time.deltaTime, 0, Space.World);
        }
        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.LeftShift))
        {
            transform.Translate(0, -velocidadVertical * Time.deltaTime, 0, Space.World);
        }
    }
}
