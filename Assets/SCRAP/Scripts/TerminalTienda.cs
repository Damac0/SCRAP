// SCRAP - WLS Studio
// TerminalTienda.cs: la terminal del taller. Abre la tienda de herramientas y mejoras.
using UnityEngine;

public class TerminalTienda : MonoBehaviour, IInteractuable
{
    public string Texto(JugadorFPS j) => "E: usar la terminal del taller (herramientas y mejoras)";
    public float TiempoMantener(JugadorFPS j) => 0f;
    public bool PuedeInteractuar(JugadorFPS j) => !j.Cargando;
    public void Interactuar(JugadorFPS j) => ScrapGame.Instancia.AbrirTienda();
}
