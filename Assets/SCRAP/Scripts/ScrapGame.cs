// SCRAP - WLS Studio
// ScrapGame.cs: gestor principal de la partida. Guarda créditos, herramientas,
// mejoras y estadísticas. La interfaz la dibuja HUDJuego.cs.
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Herramienta { LlaveInglesa = 0, Martillo = 1, Cizalla = 2, Amoladora = 3 }
public enum TipoCoche { Utilitario = 0, Sedan = 1, Furgoneta = 2, Todoterreno = 3 }

public class ScrapGame : MonoBehaviour
{
    public static ScrapGame Instancia;

    [Header("Modelos (los asigna SCRAP > Construir escenas)")]
    public GameObject[] cochesPrefab = new GameObject[4];   // utilitario, sedán, furgoneta, todoterreno
    public GameObject herramientasPrefab;

    [Header("Economía base (GDD)")]
    public int creditos = 0;
    public float precioBasePorKg = 4f;        // 4 CR por kg
    public float capacidadBaseBascula = 40f;  // 40 kg
    public int bonusCocheCompleto = 30;       // si retiras un coche sin piezas

    [Header("Herramientas")]
    public bool[] tieneHerramienta = { true, false, false, false };
    public int[] precioHerramienta = { 0, 150, 400, 900 };
    public static readonly string[] NombreHerramienta = { "Llave inglesa", "Martillo", "Cizalla", "Amoladora" };
    public static readonly string[] UsoHerramienta = { "Ruedas", "Retrovisores", "Tubos de escape", "Capós" };

    [Header("Estadísticas")]
    public int cochesProcesados = 0;
    public float kgVendidos = 0f;
    public int creditosGanados = 0;

    // ---------- Mejoras (3 niveles cada una) ----------
    [System.Serializable]
    public class Mejora
    {
        public string id, nombre, descripcion;
        public int[] precios;
        public int nivel;
        public int NivelMax => precios.Length;
        public bool Completa => nivel >= NivelMax;
        public int PrecioSiguiente => Completa ? 0 : precios[nivel];
    }

    public Mejora[] mejoras =
    {
        new Mejora{ id="UPG_01", nombre="Báscula reforzada",  descripcion="+20 kg de capacidad por nivel",     precios=new[]{150, 400, 900} },
        new Mejora{ id="UPG_02", nombre="Comprador exigente", descripcion="+1 CR por kg por nivel",            precios=new[]{200, 500, 1100} },
        new Mejora{ id="UPG_03", nombre="Manos rápidas",      descripcion="Desmontas un 20% más rápido",      precios=new[]{120, 350, 800} },
        new Mejora{ id="UPG_04", nombre="Brazo fuerte",       descripcion="Lanzas las piezas más lejos",       precios=new[]{100, 250, 600} },
        new Mejora{ id="UPG_05", nombre="Grúa engrasada",     descripcion="La grúa va un 35% más rápida",      precios=new[]{150, 400, 850} },
        new Mejora{ id="UPG_06", nombre="Botas de trabajo",   descripcion="Te mueves un 10% más rápido",       precios=new[]{100, 300, 700} },
    };

    int Nivel(string id)
    {
        foreach (var m in mejoras) if (m.id == id) return m.nivel;
        return 0;
    }

    // Valores finales que usa el resto del juego
    public float CapacidadBascula => capacidadBaseBascula + 20f * Nivel("UPG_01");
    public float PrecioPorKg => precioBasePorKg + Nivel("UPG_02");
    public float FactorTiempoDesmontaje => Mathf.Pow(0.8f, Nivel("UPG_03"));
    public float FuerzaLanzamiento => 7f * (1f + 0.35f * Nivel("UPG_04"));
    public float FactorVelocidadGrua => 1f + 0.35f * Nivel("UPG_05");
    public float FactorVelocidadJugador => 1f + 0.1f * Nivel("UPG_06");

    // ---------- Estado de interfaz ----------
    public bool TiendaAbierta { get; private set; }
    public bool Pausado { get; private set; }
    public bool UIAbierta => TiendaAbierta || Pausado;

    public System.Action<string> AlMensaje;   // HUDJuego se suscribe
    public System.Action AlCambiarDatos;      // para refrescar la tienda

    int siguienteCoche = 0;

    float siguienteLimpieza;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
        PiezaCoche.Sueltas.Clear();      // la lista es estática: se vacía al empezar partida
        QualitySettings.vSyncCount = 1;  // sin VSync la GPU renderiza cientos de FPS para nada
    }

    void Start()
    {
        BloquearCursor();
    }

    void Update()
    {
        if (Time.time >= siguienteLimpieza)
        {
            siguienteLimpieza = Time.time + 1f;
            PiezaCoche.LimpiarCaidas();
        }
        if (Entrada.Pausa())
        {
            if (TiendaAbierta) CerrarTienda();
            else SetPausa(!Pausado);
        }
    }

    public void Mensaje(string texto)
    {
        AlMensaje?.Invoke(texto);
    }

    public TipoCoche SiguienteTipoCoche()
    {
        // Los coches más grandes aparecen a medida que procesas coches
        int max = Mathf.Clamp(1 + cochesProcesados / 2, 1, 4);
        var t = (TipoCoche)(siguienteCoche % max);
        siguienteCoche++;
        return t;
    }

    public bool PuedeUsar(Herramienta h) => tieneHerramienta[(int)h];

    public void SumarCreditos(int cantidad)
    {
        creditos += cantidad;
        if (cantidad > 0) creditosGanados += cantidad;
        AlCambiarDatos?.Invoke();
    }

    // ---------- Tienda ----------
    public void AbrirTienda()
    {
        TiendaAbierta = true;
        LiberarCursor();
        AlCambiarDatos?.Invoke();
    }

    public void CerrarTienda()
    {
        TiendaAbierta = false;
        BloquearCursor();
    }

    public void ComprarHerramienta(int i)
    {
        if (tieneHerramienta[i]) return;
        if (creditos < precioHerramienta[i]) { Mensaje("No tienes créditos suficientes"); return; }
        creditos -= precioHerramienta[i];
        tieneHerramienta[i] = true;
        Mensaje("Has comprado: " + NombreHerramienta[i] + "  (tecla " + (i + 1) + ")");
        AlCambiarDatos?.Invoke();
    }

    public void ComprarMejora(Mejora m)
    {
        if (m.Completa) return;
        if (creditos < m.PrecioSiguiente) { Mensaje("No tienes créditos suficientes"); return; }
        creditos -= m.PrecioSiguiente;
        m.nivel++;
        Mensaje(m.nombre + " mejorada a nivel " + m.nivel);
        AlCambiarDatos?.Invoke();
    }

    // ---------- Pausa ----------
    public void SetPausa(bool p)
    {
        Pausado = p;
        Time.timeScale = p ? 0f : 1f;
        if (p) LiberarCursor(); else BloquearCursor();
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SCRAP_Menu");
    }

    public static void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public static void BloquearCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public static void LiberarCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
