// SCRAP - WLS Studio
// BotonMando.cs: botones del mando de la grúa.
// Verde = traer un coche nuevo. Rojo = llevarse el coche de la bahía.
using UnityEngine;

public class BotonMando : MonoBehaviour, IInteractuable
{
    public enum Accion { TraerCoche, RetirarCoche }
    public Accion accion;
    public Grua grua;

    public string Texto(JugadorFPS j)
    {
        if (grua == null) return "";
        if (grua.Ocupada) return "Grúa: " + grua.Estado;
        if (accion == Accion.TraerCoche)
            return grua.PuedeTraer ? "E: botón VERDE · traer un coche" : "Ya hay un coche en la bahía (botón ROJO para retirarlo)";
        if (grua.PuedeRetirar)
        {
            int quedan = grua.CocheEnBahia.PiezasRestantes;
            return quedan == 0 ? "E: botón ROJO · retirar el coche (bonus por desguace completo)"
                               : "E: botón ROJO · retirar el coche (le quedan " + quedan + " piezas)";
        }
        return "No hay ningún coche en la bahía";
    }

    public float TiempoMantener(JugadorFPS j) => 0f;

    public bool PuedeInteractuar(JugadorFPS j)
    {
        if (grua == null) return false;
        return accion == Accion.TraerCoche ? grua.PuedeTraer : grua.PuedeRetirar;
    }

    public void Interactuar(JugadorFPS j)
    {
        if (accion == Accion.TraerCoche) grua.TraerCoche();
        else grua.RetirarCoche();
    }
}
