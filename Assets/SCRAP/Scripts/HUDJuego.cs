// SCRAP - WLS Studio
// HUDJuego.cs: toda la interfaz de la partida, creada por código con uGUI:
// créditos, barra de herramientas, punto de mira, texto de interacción,
// barra de progreso, mensajes, ayuda, menú de pausa y tienda del taller.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDJuego : MonoBehaviour
{
    public Bascula bascula;   // para mostrar el peso cuando estás cerca

    ScrapGame juego;
    Canvas canvas;

    Text txtCreditos, txtEstadisticas, txtObjetivo, txtMensaje, txtBascula, txtAyuda;
    Image barraFondo, barraRelleno, mira;
    GameObject panelAyuda, panelPausa, panelTienda;
    Image[] ranuras = new Image[4];
    Text[] textosRanura = new Text[4];
    Text txtTiendaCreditos;
    Transform listaTienda;
    float mensajeHasta;
    readonly Queue<string> colaMensajes = new Queue<string>();

    void Start()
    {
        juego = ScrapGame.Instancia;
        juego.AlMensaje += MostrarMensaje;
        juego.AlCambiarDatos += RefrescarTienda;
        Construir();
        MostrarMensaje("Pulsa el botón VERDE del mando de la grúa para traer un coche");
    }

    void OnDestroy()
    {
        if (juego != null)
        {
            juego.AlMensaje -= MostrarMensaje;
            juego.AlCambiarDatos -= RefrescarTienda;
        }
    }

    // ---------------- Construcción ----------------
    void Construir()
    {
        canvas = UIFabrica.CrearCanvas("Canvas_HUD", 10);
        var raiz = canvas.transform;

        // Panel de créditos (arriba a la izquierda)
        var pc = UIFabrica.Panel(raiz, "Panel_Creditos", UIFabrica.FondoOscuro);
        UIFabrica.Colocar(pc.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -24), new Vector2(430, 120));
        var franja = UIFabrica.Panel(pc.transform, "Franja", UIFabrica.Amarillo);
        UIFabrica.Colocar(franja.rectTransform, new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(8, 120));
        txtCreditos = UIFabrica.Texto(pc.transform, "Creditos", "0 CR", 48, TextAnchor.UpperLeft, UIFabrica.Amarillo);
        UIFabrica.Colocar(txtCreditos.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -8), new Vector2(400, 60));
        txtEstadisticas = UIFabrica.Texto(pc.transform, "Estadisticas", "", 20, TextAnchor.UpperLeft, UIFabrica.TextoClaro);
        UIFabrica.Colocar(txtEstadisticas.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -66), new Vector2(400, 50));

        // Peso de la báscula (debajo de los créditos, solo cerca de la báscula)
        txtBascula = UIFabrica.Texto(raiz, "Bascula", "", 24, TextAnchor.UpperLeft, UIFabrica.TextoClaro);
        UIFabrica.Colocar(txtBascula.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -155), new Vector2(600, 40));

        // Barra de herramientas (abajo al centro)
        for (int i = 0; i < 4; i++)
        {
            var r = UIFabrica.Panel(raiz, "Ranura_" + (i + 1), UIFabrica.FondoOscuro);
            UIFabrica.Colocar(r.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-330 + i * 220, 24), new Vector2(200, 80));
            ranuras[i] = r;
            var t = UIFabrica.Texto(r.transform, "Texto", "", 20, TextAnchor.MiddleCenter, UIFabrica.TextoClaro);
            UIFabrica.Estirar(t.rectTransform, 6);
            textosRanura[i] = t;
        }

        // Punto de mira
        mira = UIFabrica.Panel(raiz, "Mira", new Color(1, 1, 1, 0.85f));
        UIFabrica.Colocar(mira.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8, 8));
        mira.raycastTarget = false;

        // Los elementos que cambian a menudo van en un Canvas hijo propio: así, cuando
        // cambian, Unity solo reconstruye esa capa y no todo el HUD.
        var capa = new GameObject("Capa_Dinamica", typeof(RectTransform), typeof(Canvas));
        capa.transform.SetParent(raiz, false);
        UIFabrica.Estirar((RectTransform)capa.transform);
        var dyn = capa.transform;

        // Texto de interacción + barra de progreso
        txtObjetivo = UIFabrica.Texto(dyn, "Objetivo", "", 26, TextAnchor.UpperCenter, UIFabrica.TextoClaro);
        UIFabrica.Colocar(txtObjetivo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(1100, 80));
        barraFondo = UIFabrica.Panel(dyn, "Progreso_Fondo", UIFabrica.FondoOscuro);
        UIFabrica.Colocar(barraFondo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1), new Vector2(0, -90), new Vector2(360, 18));
        barraRelleno = UIFabrica.Panel(barraFondo.transform, "Relleno", UIFabrica.Amarillo);
        UIFabrica.Colocar(barraRelleno.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(3, 0), new Vector2(0, 12));
        barraFondo.gameObject.SetActive(false);

        // Mensajes (encima de la barra de herramientas)
        txtMensaje = UIFabrica.Texto(dyn, "Mensaje", "", 28, TextAnchor.MiddleCenter, UIFabrica.Amarillo);
        UIFabrica.Colocar(txtMensaje.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 130), new Vector2(1400, 50));

        // Ayuda de controles (arriba a la derecha, F1)
        var pa = UIFabrica.Panel(raiz, "Panel_Ayuda", UIFabrica.FondoOscuro);
        UIFabrica.Colocar(pa.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -24), new Vector2(470, 210));
        panelAyuda = pa.gameObject;
        txtAyuda = UIFabrica.Texto(pa.transform, "Texto",
            "<b>CONTROLES</b>  (F1 ocultar)\n" +
            "WASD  moverse      Shift  correr\n" +
            "Ratón  mirar        Espacio  saltar\n" +
            "E  usar / coger / soltar\n" +
            "Mantener E  desmontar pieza\n" +
            "Clic izquierdo  lanzar pieza\n" +
            "1-4  herramienta      Esc  pausa", 20, TextAnchor.UpperLeft, UIFabrica.TextoClaro);
        txtAyuda.supportRichText = true;
        UIFabrica.Estirar(txtAyuda.rectTransform, 14);

        ConstruirPausa(raiz);
        ConstruirTienda(raiz);
    }

    void ConstruirPausa(Transform raiz)
    {
        var fondo = UIFabrica.Panel(raiz, "Panel_Pausa", new Color(0, 0, 0, 0.6f));
        UIFabrica.Estirar(fondo.rectTransform);
        panelPausa = fondo.gameObject;

        var caja = UIFabrica.Panel(fondo.transform, "Caja", UIFabrica.FondoOscuro);
        UIFabrica.Colocar(caja.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520, 440));
        var titulo = UIFabrica.Texto(caja.transform, "Titulo", "PAUSA", 56, TextAnchor.MiddleCenter, UIFabrica.Amarillo);
        UIFabrica.Colocar(titulo.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(480, 80));

        var b1 = UIFabrica.Boton(caja.transform, "Boton_Reanudar", "Reanudar", 28, () => juego.SetPausa(false));
        UIFabrica.Colocar((RectTransform)b1.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -130), new Vector2(400, 70));
        var b2 = UIFabrica.Boton(caja.transform, "Boton_Menu", "Menú principal", 28, () => juego.VolverAlMenu());
        UIFabrica.Colocar((RectTransform)b2.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -220), new Vector2(400, 70));
        var b3 = UIFabrica.Boton(caja.transform, "Boton_Salir", "Salir del juego", 28, ScrapGame.Salir);
        UIFabrica.Colocar((RectTransform)b3.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -310), new Vector2(400, 70));
        panelPausa.SetActive(false);
    }

    void ConstruirTienda(Transform raiz)
    {
        var fondo = UIFabrica.Panel(raiz, "Panel_Tienda", new Color(0, 0, 0, 0.6f));
        UIFabrica.Estirar(fondo.rectTransform);
        panelTienda = fondo.gameObject;

        var caja = UIFabrica.Panel(fondo.transform, "Caja", UIFabrica.FondoOscuro);
        UIFabrica.Colocar(caja.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100, 880));

        var titulo = UIFabrica.Texto(caja.transform, "Titulo", "TERMINAL DEL TALLER", 44, TextAnchor.MiddleLeft, UIFabrica.Amarillo);
        UIFabrica.Colocar(titulo.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -20), new Vector2(700, 70));
        txtTiendaCreditos = UIFabrica.Texto(caja.transform, "Creditos", "", 36, TextAnchor.MiddleRight, UIFabrica.TextoClaro);
        UIFabrica.Colocar(txtTiendaCreditos.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -20), new Vector2(360, 70));

        var lista = new GameObject("Lista", typeof(RectTransform), typeof(VerticalLayoutGroup));
        lista.transform.SetParent(caja.transform, false);
        var rl = (RectTransform)lista.transform;
        rl.anchorMin = new Vector2(0, 0); rl.anchorMax = new Vector2(1, 1);
        rl.offsetMin = new Vector2(40, 110); rl.offsetMax = new Vector2(-40, -105);
        var vl = lista.GetComponent<VerticalLayoutGroup>();
        vl.spacing = 8; vl.childControlHeight = false; vl.childControlWidth = true;
        vl.childForceExpandHeight = false; vl.childForceExpandWidth = true;
        listaTienda = lista.transform;

        var cerrar = UIFabrica.Boton(caja.transform, "Boton_Cerrar", "Cerrar (Esc)", 28, () => juego.CerrarTienda());
        UIFabrica.Colocar((RectTransform)cerrar.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 25), new Vector2(360, 66));
        panelTienda.SetActive(false);
    }

    // Filas de la tienda: se rehacen cada vez que cambia algo
    void RefrescarTienda()
    {
        if (listaTienda == null) return;
        for (int i = listaTienda.childCount - 1; i >= 0; i--) Destroy(listaTienda.GetChild(i).gameObject);
        txtTiendaCreditos.text = juego.creditos + " CR";

        Cabecera("HERRAMIENTAS");
        for (int i = 1; i < 4; i++)
        {
            int idx = i;
            bool tiene = juego.tieneHerramienta[i];
            Fila(ScrapGame.NombreHerramienta[i], "Desmonta: " + ScrapGame.UsoHerramienta[i],
                 tiene ? "COMPRADA" : juego.precioHerramienta[i] + " CR",
                 !tiene && juego.creditos >= juego.precioHerramienta[i],
                 () => juego.ComprarHerramienta(idx));
        }
        Cabecera("MEJORAS");
        foreach (var m in juego.mejoras)
        {
            var mm = m;
            string nivel = "   (nivel " + m.nivel + "/" + m.NivelMax + ")";
            Fila(m.nombre + nivel, m.descripcion,
                 m.Completa ? "MÁXIMO" : m.PrecioSiguiente + " CR",
                 !m.Completa && juego.creditos >= m.PrecioSiguiente,
                 () => juego.ComprarMejora(mm));
        }
    }

    void Cabecera(string texto)
    {
        var t = UIFabrica.Texto(listaTienda, "Cabecera", texto, 22, TextAnchor.LowerLeft, UIFabrica.Amarillo);
        ((RectTransform)t.transform).sizeDelta = new Vector2(0, 40);
    }

    void Fila(string nombre, string descripcion, string textoBoton, bool activo, UnityEngine.Events.UnityAction accion)
    {
        var f = UIFabrica.Panel(listaTienda, "Fila", UIFabrica.FondoMedio);
        ((RectTransform)f.transform).sizeDelta = new Vector2(0, 62);
        var n = UIFabrica.Texto(f.transform, "Nombre", nombre, 24, TextAnchor.UpperLeft, UIFabrica.TextoClaro);
        UIFabrica.Colocar(n.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -4), new Vector2(700, 30));
        var d = UIFabrica.Texto(f.transform, "Descripcion", descripcion, 18, TextAnchor.UpperLeft, UIFabrica.TextoApagado);
        UIFabrica.Colocar(d.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -34), new Vector2(700, 26));
        var b = UIFabrica.Boton(f.transform, "Boton", textoBoton, 22, accion);
        UIFabrica.Colocar((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(200, 46));
        b.interactable = activo;
    }

    // ---------------- Actualización ----------------
    void MostrarMensaje(string t)
    {
        colaMensajes.Enqueue(t);
        if (colaMensajes.Count > 3) colaMensajes.Dequeue();
    }

    // OPTIMIZACIÓN: cada texto solo se reescribe cuando su valor cambia. Asignar
    // Text.text crea un string y obliga a reconstruir la malla del Canvas, así que
    // hacerlo en cada frame es caro. Aquí casi todos los frames no tocan nada.
    int ultCreditos = int.MinValue, ultCoches = -1, ultHerr = -1, ultMascaraHerr = -1, ultVersionBascula = -1;
    float ultKg = -1f, ultPrecio = -1f, ultCapacidad = -1f, ultProgreso = -1f;
    string ultObjetivo;
    bool ultCercaBascula, ultUI;
    static readonly Color ColorRanuraActiva = new Color(0.45f, 0.36f, 0.06f, 0.95f);

    void Update()
    {
        if (juego == null || canvas == null) return;
        if (Entrada.Ayuda()) panelAyuda.SetActive(!panelAyuda.activeSelf);

        if (juego.creditos != ultCreditos)
        {
            ultCreditos = juego.creditos;
            txtCreditos.text = ultCreditos + " CR";
        }
        if (juego.cochesProcesados != ultCoches || juego.kgVendidos != ultKg || juego.PrecioPorKg != ultPrecio)
        {
            ultCoches = juego.cochesProcesados; ultKg = juego.kgVendidos; ultPrecio = juego.PrecioPorKg;
            txtEstadisticas.text = "Coches: " + ultCoches + "    Vendido: " + ultKg.ToString("0.#") + " kg\n" +
                                   "Precio: " + ultPrecio + " CR/kg";
        }

        // Herramientas: solo si cambia la equipada o las compradas
        var j = JugadorFPS.Instancia;
        int herr = j != null ? (int)j.herramientaActual : -1;
        int mascara = 0;
        for (int i = 0; i < 4; i++) if (juego.tieneHerramienta[i]) mascara |= 1 << i;
        if (herr != ultHerr || mascara != ultMascaraHerr)
        {
            ultHerr = herr; ultMascaraHerr = mascara;
            for (int i = 0; i < 4; i++)
            {
                bool tiene = (mascara & (1 << i)) != 0;
                bool activa = herr == i;
                ranuras[i].color = activa ? ColorRanuraActiva : UIFabrica.FondoOscuro;
                textosRanura[i].text = (i + 1) + "  " + ScrapGame.NombreHerramienta[i] + "\n<size=15>" +
                                       (tiene ? ScrapGame.UsoHerramienta[i] : "BLOQUEADA") + "</size>";
                textosRanura[i].color = tiene ? (activa ? UIFabrica.Amarillo : UIFabrica.TextoClaro) : UIFabrica.TextoApagado;
            }
        }

        // Interacción
        bool ui = juego.UIAbierta;
        if (ui != ultUI) { ultUI = ui; mira.enabled = !ui; }
        string objetivo = (!ui && j != null) ? j.TextoObjetivo : "";
        if (objetivo != ultObjetivo) { ultObjetivo = objetivo; txtObjetivo.text = objetivo; }
        float prog = (!ui && j != null) ? j.Progreso : 0f;
        if (prog != ultProgreso)
        {
            if ((prog > 0f) != (ultProgreso > 0f)) barraFondo.gameObject.SetActive(prog > 0f);
            ultProgreso = prog;
            barraRelleno.rectTransform.sizeDelta = new Vector2(354f * prog, 12);
        }

        // Báscula (distancia al cuadrado: evita la raíz cuadrada)
        bool cerca = bascula != null && j != null &&
                     (j.transform.position - bascula.transform.position).sqrMagnitude < 144f;
        if (cerca)
        {
            if (!ultCercaBascula || bascula.Version != ultVersionBascula || juego.CapacidadBascula != ultCapacidad)
            {
                ultVersionBascula = bascula.Version; ultCapacidad = juego.CapacidadBascula;
                txtBascula.text = "Báscula: " + bascula.PesoActual + " / " + ultCapacidad + " kg  ·  " + bascula.ValorActual + " CR";
                txtBascula.color = bascula.Sobrecarga ? UIFabrica.Rojo : UIFabrica.TextoClaro;
            }
        }
        else if (ultCercaBascula) txtBascula.text = "";
        ultCercaBascula = cerca;

        // Mensajes
        if (Time.unscaledTime > mensajeHasta)
        {
            if (colaMensajes.Count > 0)
            {
                txtMensaje.text = colaMensajes.Dequeue();
                mensajeHasta = Time.unscaledTime + 3.5f;
            }
            else if (txtMensaje.text.Length > 0) txtMensaje.text = "";
        }

        // Paneles
        if (panelPausa.activeSelf != juego.Pausado) panelPausa.SetActive(juego.Pausado);
        if (panelTienda.activeSelf != juego.TiendaAbierta)
        {
            panelTienda.SetActive(juego.TiendaAbierta);
            if (juego.TiendaAbierta) RefrescarTienda();
        }
    }
}
