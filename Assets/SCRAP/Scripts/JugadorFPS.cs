// SCRAP - WLS Studio
// JugadorFPS.cs: movimiento en primera persona, cámara, interacción con E,
// cargar y lanzar piezas y cambiar de herramienta (teclas 1-4).
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class JugadorFPS : MonoBehaviour
{
    public static JugadorFPS Instancia;

    [Header("Referencias")]
    public Camera camara;

    [Header("Movimiento")]
    public float velocidad = 4.5f;
    public float velocidadCorrer = 7.5f;
    public float salto = 1.1f;
    public float gravedad = -18f;
    public float sensibilidad = 1.2f;

    [Header("Interacción")]
    public float alcance = 3.2f;

    public Herramienta herramientaActual = Herramienta.LlaveInglesa;
    public string TextoObjetivo { get; private set; }
    public float Progreso { get; private set; }
    public bool Cargando => cargada != null;

    CharacterController cc;
    float pitch, velY;
    IInteractuable objetivo;
    IInteractuable objetivoProgreso;
    float tiempoMantenido;
    PiezaCoche cargada;
    Transform puntoCarga;
    Transform mano;
    GameObject[] modelosHerramienta = new GameObject[4];

    void Awake()
    {
        Instancia = this;
        cc = GetComponent<CharacterController>();
        if (camara == null) camara = GetComponentInChildren<Camera>();
    }

    void Start()
    {
        ScrapGame.BloquearCursor();

        puntoCarga = new GameObject("PuntoCarga").transform;
        puntoCarga.SetParent(camara.transform, false);
        puntoCarga.localPosition = new Vector3(0f, -0.15f, 1.6f);

        mano = new GameObject("Mano").transform;
        mano.SetParent(camara.transform, false);
        mano.localPosition = new Vector3(0.34f, -0.32f, 0.75f);
        mano.localRotation = Quaternion.Euler(-30f, -15f, 8f);
        mano.localScale = Vector3.one * 0.75f;
        PrepararModelosHerramienta();
        MostrarHerramienta();
    }

    // Separa las 4 herramientas del FBX y las coloca en la mano
    void PrepararModelosHerramienta()
    {
        var juego = ScrapGame.Instancia;
        if (juego == null || juego.herramientasPrefab == null) return;
        var inst = Instantiate(juego.herramientasPrefab);
        string[] nombres = { "Llave_Inglesa", "Martillo", "Cizalla", "Amoladora" };
        for (int i = 0; i < 4; i++)
        {
            var t = Utilidades.BuscarHijo(inst.transform, nombres[i]);
            if (t == null) continue;
            foreach (var c in t.GetComponentsInChildren<Collider>()) Destroy(c);
            foreach (var r in t.GetComponentsInChildren<Renderer>())
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Vector3 escala = t.lossyScale;
            t.SetParent(mano, true);
            t.localRotation = Quaternion.identity;
            t.localScale = escala; // así le afecta la escala de la mano (0,75)
            // Centrar la herramienta en la mano
            var b = Utilidades.Limites(t.gameObject);
            t.position += mano.position - b.center;
            modelosHerramienta[i] = t.gameObject;
        }
        Destroy(inst);
    }

    void MostrarHerramienta()
    {
        for (int i = 0; i < 4; i++)
            if (modelosHerramienta[i] != null)
                modelosHerramienta[i].SetActive(i == (int)herramientaActual && !Cargando);
    }

    void Update()
    {
        var juego = ScrapGame.Instancia;
        bool ui = juego != null && juego.UIAbierta;

        if (!ui) Mirar();
        Mover(ui);
        if (ui) { Progreso = 0f; return; }

        // Cambio de herramienta
        int n = Entrada.TeclaNumero();
        if (n >= 0)
        {
            if (juego.tieneHerramienta[n]) { herramientaActual = (Herramienta)n; MostrarHerramienta(); }
            else juego.Mensaje(ScrapGame.NombreHerramienta[n] + " está bloqueada. Cómprala en la terminal del taller.");
        }

        if (Cargando) { ActualizarCarga(); return; }
        BuscarObjetivo();
        GestionarInteraccion();
    }

    void Mirar()
    {
        Vector2 d = Entrada.Raton() * sensibilidad;
        transform.Rotate(0f, d.x, 0f);
        pitch = Mathf.Clamp(pitch - d.y, -85f, 85f);
        camara.transform.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void Mover(bool ui)
    {
        Vector2 m = ui ? Vector2.zero : Entrada.Mover();
        float v = ((!ui && Entrada.Correr()) ? velocidadCorrer : velocidad) * (ScrapGame.Instancia != null ? ScrapGame.Instancia.FactorVelocidadJugador : 1f);
        Vector3 dir = (transform.right * m.x + transform.forward * m.y) * v;

        if (cc.isGrounded)
        {
            if (velY < 0f) velY = -2f;
            if (!ui && Entrada.Saltar()) velY = Mathf.Sqrt(salto * -2f * gravedad);
        }
        velY += gravedad * Time.deltaTime;
        dir.y = velY;
        cc.Move(dir * Time.deltaTime);

        // Red de seguridad por si se cae del mapa
        if (transform.position.y < -20f)
        {
            cc.enabled = false;
            transform.position = new Vector3(0f, 2f, 10f);
            cc.enabled = true;
        }
    }

    // OPTIMIZACIÓN: el componente interactuable solo se busca cuando el rayo toca un
    // collider distinto, y el texto (que crea strings) se rehace como mucho 10 veces/s.
    Collider ultimoCollider;
    float siguienteTexto;
    const int MascaraRayo = ~(1 << 2); // todo menos Ignore Raycast

    void BuscarObjetivo()
    {
        Transform cam = camara.transform;
        Collider tocado = null;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, alcance, MascaraRayo, QueryTriggerInteraction.Ignore))
            tocado = hit.collider;

        bool cambio = tocado != ultimoCollider;
        if (cambio)
        {
            ultimoCollider = tocado;
            objetivo = tocado != null ? tocado.GetComponentInParent<IInteractuable>() : null;
        }
        if (objetivo == null) { TextoObjetivo = ""; return; }
        if (cambio || Time.time >= siguienteTexto)
        {
            siguienteTexto = Time.time + 0.1f;
            TextoObjetivo = objetivo.Texto(this);
        }
    }

    void GestionarInteraccion()
    {
        if (objetivo == null || !objetivo.PuedeInteractuar(this))
        {
            Progreso = 0f; tiempoMantenido = 0f; objetivoProgreso = null;
            return;
        }

        float necesario = objetivo.TiempoMantener(this);
        if (necesario <= 0f)
        {
            Progreso = 0f;
            if (Entrada.Interactuar()) objetivo.Interactuar(this);
            return;
        }

        if (objetivoProgreso != objetivo) { objetivoProgreso = objetivo; tiempoMantenido = 0f; }
        if (Entrada.InteractuarMantenido())
        {
            tiempoMantenido += Time.deltaTime;
            Progreso = Mathf.Clamp01(tiempoMantenido / necesario);
            if (tiempoMantenido >= necesario)
            {
                objetivo.Interactuar(this);
                tiempoMantenido = 0f; Progreso = 0f; objetivoProgreso = null;
            }
        }
        else { tiempoMantenido = 0f; Progreso = 0f; }
    }

    // ---------- Cargar piezas ----------
    public void Coger(PiezaCoche p)
    {
        cargada = p;
        ultimoCollider = null; objetivo = null;
        TextoObjetivo = "E: soltar " + p.Nombre + " (" + p.masa + " kg) · Clic: lanzar";
        p.AlCoger();
        var cs = p.Colliders;
        for (int i = 0; i < cs.Length; i++) Physics.IgnoreCollision(cc, cs[i], true);
        MostrarHerramienta();
    }

    void ActualizarCarga()
    {
        if (cargada == null) { MostrarHerramienta(); return; }
        Progreso = 0f;
        if (Entrada.Interactuar()) Soltar(Vector3.zero);
        else if (Entrada.ClickIzquierdo()) Soltar(camara.transform.forward * ScrapGame.Instancia.FuerzaLanzamiento);
    }

    // La física de la pieza cargada va en FixedUpdate (paso de física), no en Update
    void FixedUpdate()
    {
        if (cargada == null) return;
        var rb = cargada.Cuerpo;
        if (rb == null) return;
        Vector3 diferencia = puntoCarga.position - rb.worldCenterOfMass;
        if (diferencia.sqrMagnitude > 9f) { Soltar(Vector3.zero); return; } // se ha enganchado: se suelta
        rb.linearVelocity = diferencia * 12f;
        rb.angularVelocity *= 0.8f;
    }

    void Soltar(Vector3 impulso)
    {
        if (cargada == null) return;
        var p = cargada;
        cargada = null;
        TextoObjetivo = "";
        p.AlSoltar(impulso);
        var cs = p.Colliders;
        for (int i = 0; i < cs.Length; i++) if (cs[i] != null) Physics.IgnoreCollision(cc, cs[i], false);
        MostrarHerramienta();
    }
}
