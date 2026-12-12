// SCRAP - WLS Studio
// BotonVenta.cs: el botón rojo del terminal de la báscula. Vende lo que hay encima.
using UnityEngine;

public class BotonVenta : MonoBehaviour, IInteractuable
{
    public Bascula bascula;

    public string Texto(JugadorFPS j)
    {
        if (bascula == null) return "";
        var juego = ScrapGame.Instancia;
        if (bascula.NumPiezas == 0) return "Báscula vacía · lanza piezas encima para venderlas";
        string t = "E: VENDER " + bascula.PesoActual + " / " + juego.CapacidadBascula + " kg  →  " + bascula.ValorActual + " CR";
        if (bascula.Sobrecarga) t = "¡SOBRECARGA! " + bascula.PesoActual + " / " + juego.CapacidadBascula + " kg";
        return t;
    }

    public float TiempoMantener(JugadorFPS j) => 0f;
    public bool PuedeInteractuar(JugadorFPS j) => bascula != null;
    public void Interactuar(JugadorFPS j) => bascula.Vender();
}
