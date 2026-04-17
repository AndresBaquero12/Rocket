using UnityEngine;
using TMPro;

public class Marcador : MonoBehaviour
{
    public static int golesJugador1 = 0;
    public static int golesJugador2 = 0;

    public TMP_Text textoJugador1;
    public TMP_Text textoJugador2;

    void Update()
    {
        textoJugador1.text = "Jugador 1: " + golesJugador1;
        textoJugador2.text = "Jugador 2: " + golesJugador2;
    }
}