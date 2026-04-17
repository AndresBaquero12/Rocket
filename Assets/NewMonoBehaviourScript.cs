using UnityEngine;

public class CarroMovimiento : MonoBehaviour
{
    public float velocidad = 10f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float horizontal = 0f;
        float vertical = 0f;

        // Cambia las teclas aquí a lo que necesites
        if (Input.GetKey(KeyCode.A)) vertical =  1f;
        if (Input.GetKey(KeyCode.D)) vertical = -1f;
        if (Input.GetKey(KeyCode.S)) horizontal = -1f;
        if (Input.GetKey(KeyCode.W)) horizontal =  1f;

        Vector3 movimiento = new Vector3(horizontal, 0f, vertical);
        rb.MovePosition(rb.position + movimiento * velocidad * Time.fixedDeltaTime);
    }
}