// SCRAP - WLS Studio
// Coche.cs: prepara un coche recién creado. Busca sus piezas por nombre
// (Rueda_*, Retrovisor_*, Escape, Capo) y les pone la masa del GDD.
using System.Collections.Generic;
using UnityEngine;

public class Coche : MonoBehaviour
{
    public TipoCoche tipo;
    public bool EnGrua;
    public List<PiezaCoche> piezas = new List<PiezaCoche>();
    readonly List<Collider> collidersChasis = new List<Collider>();

    // Masas en kg del GDD: [coche, pieza]  (Rueda, Retrovisor, Escape, Capó)
    static readonly float[,] Masas =
    {
        { 8f,  1f,   5f, 11f },   // Utilitario
        { 10f, 1.5f, 6f, 13f },   // Sedán
        { 16f, 2.5f, 9f, 18f },   // Furgoneta
        { 14f, 2f,   7f, 15f },   // Todoterreno
    };

    public static readonly string[] NombreCoche = { "Utilitario", "Sedán", "Furgoneta", "Todoterreno" };

    public void Configurar(TipoCoche t)
    {
        tipo = t;
        Utilidades.AnadirColliders(gameObject, false);

        foreach (var tr in GetComponentsInChildren<Transform>())
        {
            if (tr == transform) continue;
            if (!TipoDeNombre(tr.name, out TipoPieza tp)) continue;
            if (tr.GetComponentInParent<PiezaCoche>() != null) continue; // ya es parte de otra pieza
            var p = tr.gameObject.AddComponent<PiezaCoche>();
            p.tipo = tp;
            p.masa = Masas[(int)t, (int)tp];
            p.coche = this;
            p.RefrescarColliders();
            piezas.Add(p);
        }

        foreach (var c in GetComponentsInChildren<Collider>())
            if (c.GetComponentInParent<PiezaCoche>() == null) collidersChasis.Add(c);
    }

    static bool TipoDeNombre(string n, out TipoPieza tp)
    {
        tp = TipoPieza.Rueda;
        if (n.StartsWith("Rueda")) { tp = TipoPieza.Rueda; return true; }
        if (n.StartsWith("Retrovisor")) { tp = TipoPieza.Retrovisor; return true; }
        if (n.StartsWith("Escape")) { tp = TipoPieza.Escape; return true; }
        if (n.StartsWith("Capo")) { tp = TipoPieza.Capo; return true; }
        return false;
    }

    public int PiezasRestantes
    {
        get
        {
            int n = 0;
            foreach (var p in piezas) if (p != null && !p.suelta) n++;
            return n;
        }
    }

    // La pieza ya no choca con el coche del que sale (evita que salga disparada)
    public void PiezaDesmontada(PiezaCoche p)
    {
        var propios = p.Colliders;
        for (int i = 0; i < propios.Length; i++)
        {
            var a = propios[i];
            for (int k = 0; k < collidersChasis.Count; k++)
                if (collidersChasis[k] != null) Physics.IgnoreCollision(a, collidersChasis[k], true);
            for (int k = 0; k < piezas.Count; k++)
            {
                var otra = piezas[k];
                if (otra == null || otra == p || otra.suelta) continue;
                var cs = otra.Colliders;
                for (int m = 0; m < cs.Length; m++) Physics.IgnoreCollision(a, cs[m], true);
            }
        }
        ScrapGame.Instancia.Mensaje(p.Nombre + " desmontada. Quedan " + PiezasRestantes + " piezas en el coche");
    }
}
