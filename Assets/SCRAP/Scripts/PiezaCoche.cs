// SCRAP - WLS Studio
// PiezaCoche.cs: una pieza desmontable de un coche (rueda, retrovisor, escape o capó).
// Mientras está montada, se desmonta manteniendo E con la herramienta correcta.
// Al desmontarla pasa a tus manos; la puedes soltar (E) o lanzar (clic) a la báscula.
//
// OPTIMIZACIÓN: las piezas sueltas se apuntan en una lista estática (Sueltas).
// La báscula y el limpiador recorren esa lista en vez de hacer consultas de física,
// y la pieza no tiene Update propio. Hay un tope de piezas físicas (GDD: 120).
using System.Collections.Generic;
using UnityEngine;

public enum TipoPieza { Rueda = 0, Retrovisor = 1, Escape = 2, Capo = 3 }

public class PiezaCoche : MonoBehaviour, IInteractuable
{
    public const int MaxPiezasSueltas = 120;
    public static readonly List<PiezaCoche> Sueltas = new List<PiezaCoche>(MaxPiezasSueltas + 8);

    public TipoPieza tipo;
    public float masa = 5f;
    public bool suelta;
    public Coche coche;

    public Rigidbody Cuerpo { get; private set; }
    public bool Cargada { get; private set; }
    public Collider[] Colliders { get; private set; }

    static readonly float[] TiempoBase = { 1.5f, 1.0f, 2.0f, 2.5f };
    static readonly string[] Nombres = { "Rueda", "Retrovisor", "Tubo de escape", "Capó" };

    public string Nombre => Nombres[(int)tipo];
    public Herramienta HerramientaNecesaria => (Herramienta)(int)tipo;

    void Awake()
    {
        Colliders = GetComponentsInChildren<Collider>();
    }

    // Coche.Configurar añade los colliders después de crear la pieza: los volvemos a leer
    public void RefrescarColliders() => Colliders = GetComponentsInChildren<Collider>();

    public string Texto(JugadorFPS j)
    {
        var juego = ScrapGame.Instancia;
        if (suelta) return "E: coger " + Nombre + " (" + masa + " kg)";
        var h = HerramientaNecesaria;
        string nh = ScrapGame.NombreHerramienta[(int)h];
        if (coche != null && coche.EnGrua) return Nombre + " (el coche está colgado de la grúa)";
        if (!juego.PuedeUsar(h)) return Nombre + ": necesitas " + nh + " (cómprala en la terminal del taller)";
        if (j.herramientaActual != h) return Nombre + ": equipa " + nh + " (tecla " + ((int)h + 1) + ")";
        return "Mantén E: desmontar " + Nombre + " (" + masa + " kg)";
    }

    public float TiempoMantener(JugadorFPS j)
    {
        if (suelta) return 0f;
        return TiempoBase[(int)tipo] * ScrapGame.Instancia.FactorTiempoDesmontaje;
    }

    public bool PuedeInteractuar(JugadorFPS j)
    {
        if (j.Cargando) return false;
        if (suelta) return !Cargada;
        if (coche != null && coche.EnGrua) return false;
        var h = HerramientaNecesaria;
        return ScrapGame.Instancia.PuedeUsar(h) && j.herramientaActual == h;
    }

    public void Interactuar(JugadorFPS j)
    {
        if (!suelta) Desmontar();
        j.Coger(this);
    }

    // Para el truco del editor: la desmonta y la deja caer sin cogerla
    public void DesmontarYSoltar()
    {
        if (suelta) return;
        Desmontar();
        AlSoltar(Vector3.up * 2f);
    }

    void Desmontar()
    {
        suelta = true;
        transform.SetParent(null, true);

        // Colliders convexos para que pueda tener física
        for (int i = 0; i < Colliders.Length; i++)
            if (Colliders[i] is MeshCollider mc) mc.convex = true;

        Cuerpo = gameObject.AddComponent<Rigidbody>();
        Cuerpo.mass = masa;
        Cuerpo.interpolation = RigidbodyInterpolation.Interpolate;
        // Especulativa: evita atravesar paredes al lanzar y es más barata que ContinuousDynamic
        Cuerpo.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        Cuerpo.sleepThreshold = 0.05f;

        if (coche != null) coche.PiezaDesmontada(this);
        Registrar();
    }

    void Registrar()
    {
        Sueltas.Add(this);
        if (Sueltas.Count <= MaxPiezasSueltas) return;
        // Tope alcanzado: se elimina la pieza suelta más antigua que nadie lleva en la mano
        for (int i = 0; i < Sueltas.Count; i++)
        {
            var vieja = Sueltas[i];
            if (vieja != null && vieja != this && !vieja.Cargada)
            {
                Destroy(vieja.gameObject);
                Sueltas.RemoveAt(i);
                return;
            }
        }
    }

    void OnDestroy()
    {
        if (suelta) Sueltas.Remove(this);
    }

    public void AlCoger()
    {
        Cargada = true;
        if (Cuerpo != null)
        {
            Cuerpo.useGravity = false;
            Cuerpo.linearVelocity = Vector3.zero;
            Cuerpo.WakeUp();
        }
        PonerCapa(2); // Ignore Raycast: el rayo del jugador la atraviesa
    }

    public void AlSoltar(Vector3 impulso)
    {
        Cargada = false;
        PonerCapa(0);
        if (Cuerpo != null)
        {
            Cuerpo.useGravity = true;
            Cuerpo.linearVelocity = Vector3.zero;
            Cuerpo.AddForce(impulso, ForceMode.VelocityChange);
        }
    }

    void PonerCapa(int capa)
    {
        for (int i = 0; i < Colliders.Length; i++) Colliders[i].gameObject.layer = capa;
        gameObject.layer = capa;
    }

    // Llamado por ScrapGame cada segundo: borra piezas caídas fuera del mapa
    public static void LimpiarCaidas()
    {
        for (int i = Sueltas.Count - 1; i >= 0; i--)
        {
            var p = Sueltas[i];
            if (p == null) { Sueltas.RemoveAt(i); continue; }
            if (p.transform.position.y < -30f) Destroy(p.gameObject);
        }
    }
}
