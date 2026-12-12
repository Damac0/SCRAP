// SCRAP - WLS Studio
// Bascula.cs: pesa las piezas que hay sobre la plataforma y las vende
// a precio por kg cuando pulsas el botón de venta.
//
// OPTIMIZACIÓN: no usa consultas de física ni Update por frame. Cada 0,15 s
// recorre la lista de piezas sueltas (PiezaCoche.Sueltas) y mira si su centro
// está dentro de la zona de la plataforma. Cero asignaciones de memoria.
using System.Collections.Generic;
using UnityEngine;

public class Bascula : MonoBehaviour
{
    public Transform plataforma;
    public float alturaZona = 2f;
    public float intervaloPesado = 0.15f;

    Bounds zona;
    float siguientePesado;
    readonly List<PiezaCoche> encima = new List<PiezaCoche>(32);

    public float PesoActual { get; private set; }
    public int NumPiezas => encima.Count;
    // Cambia cada vez que el peso cambia: el HUD solo reescribe el texto entonces
    public int Version { get; private set; }

    void Start()
    {
        var b = Utilidades.Limites(plataforma != null ? plataforma.gameObject : gameObject);
        zona = new Bounds(new Vector3(b.center.x, b.max.y + alturaZona * 0.5f, b.center.z),
                          new Vector3(b.size.x, alturaZona, b.size.z));
    }

    void Update()
    {
        if (Time.time < siguientePesado) return;
        siguientePesado = Time.time + intervaloPesado;
        Pesar();
    }

    void Pesar()
    {
        float peso = 0f;
        encima.Clear();
        var lista = PiezaCoche.Sueltas;
        for (int i = 0; i < lista.Count; i++)
        {
            var p = lista[i];
            if (p == null || p.Cargada || p.Cuerpo == null) continue;
            if (!zona.Contains(p.Cuerpo.worldCenterOfMass)) continue;
            encima.Add(p);
            peso += p.masa;
        }
        if (!Mathf.Approximately(peso, PesoActual)) Version++;
        PesoActual = peso;
    }

    public bool Sobrecarga => PesoActual > ScrapGame.Instancia.CapacidadBascula;
    public int ValorActual => Mathf.RoundToInt(PesoActual * ScrapGame.Instancia.PrecioPorKg);

    public void Vender()
    {
        var juego = ScrapGame.Instancia;
        Pesar(); // peso exacto en el momento de vender
        if (encima.Count == 0) { juego.Mensaje("No hay piezas sobre la báscula"); return; }
        if (Sobrecarga) { juego.Mensaje("¡Sobrecarga! Máximo " + juego.CapacidadBascula + " kg. Quita alguna pieza"); return; }

        int pago = ValorActual;
        float kg = PesoActual;
        for (int i = 0; i < encima.Count; i++) if (encima[i] != null) Destroy(encima[i].gameObject);
        encima.Clear();
        PesoActual = 0f;
        Version++;
        juego.kgVendidos += kg;
        juego.SumarCreditos(pago);
        juego.Mensaje("Vendido: " + kg + " kg  →  +" + pago + " CR");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(zona.center, zona.size);
    }
}
