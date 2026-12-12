// SCRAP - WLS Studio
// CamaraMenu.cs: la cámara del menú gira despacio alrededor del desguace.
using UnityEngine;

public class CamaraMenu : MonoBehaviour
{
    public Vector3 centro = new Vector3(0f, 2f, -6f);
    public float radio = 26f;
    public float altura = 9f;
    public float velocidad = 4f;   // grados por segundo
    float angulo = 200f;

    void Update()
    {
        angulo += velocidad * Time.deltaTime;
        float r = angulo * Mathf.Deg2Rad;
        transform.position = centro + new Vector3(Mathf.Sin(r) * radio, altura, Mathf.Cos(r) * radio);
        transform.LookAt(centro);
    }
}
