using UnityEngine;

public class Carro2Movimiento : MonoBehaviour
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

        if (Input.GetKey(KeyCode.LeftArrow))  vertical =  -1f;
        if (Input.GetKey(KeyCode.RightArrow)) vertical = 1f;
        if (Input.GetKey(KeyCode.DownArrow))  horizontal = 1f;
        if (Input.GetKey(KeyCode.UpArrow))    horizontal =  -1f;

        Vector3 movimiento = new Vector3(horizontal, 0f, vertical);
        rb.MovePosition(rb.position + movimiento * velocidad * Time.fixedDeltaTime);
    }
}