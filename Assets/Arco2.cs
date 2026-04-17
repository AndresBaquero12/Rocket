using UnityEngine;
using TMPro;

public class Arco2 : MonoBehaviour
{
    public GameObject balon;
    public GameObject player1;
    public GameObject player2;

    public Vector3 puntoRegresoBalon;
    public Vector3 puntoRegresoCarro1;
    public Vector3 puntoRegresoCarro2;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Balon"))
        {
            Debug.Log("¡Gol!");
            Marcador.golesJugador2++; // <- cambia a golesJugador2 en el otro arco

            Rigidbody rb = balon.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            balon.transform.position = puntoRegresoBalon;

            player1.transform.position = puntoRegresoCarro1;
            player2.transform.position = puntoRegresoCarro2;
        }
    }
}