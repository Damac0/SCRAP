// SCRAP - WLS Studio
// MenuPrincipal.cs: menú de inicio con el desguace de fondo.
// Botones: Jugar, Controles, Créditos y Salir.
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipal : MonoBehaviour
{
    public string escenaJuego = "SCRAP_Juego";

    GameObject panelBotones, panelControles, panelCreditos;

    void Start()
    {
        Time.timeScale = 1f;
        ScrapGame.LiberarCursor();
        Construir();
    }

    void Construir()
    {
        var canvas = UIFabrica.CrearCanvas("Canvas_Menu", 10);
        var raiz = canvas.transform;

        // Degradado oscuro a la izquierda para que se lea el texto
        var lateral = UIFabrica.Panel(raiz, "Lateral", new Color(0.05f, 0.05f, 0.06f, 0.82f));
        var rl = lateral.rectTransform;
        rl.anchorMin = new Vector2(0, 0); rl.anchorMax = new Vector2(0, 1);
        rl.pivot = new Vector2(0, 0.5f);
        rl.sizeDelta = new Vector2(640, 0);
        rl.anchoredPosition = Vector2.zero;
        var franja = UIFabrica.Panel(lateral.transform, "Franja", UIFabrica.Amarillo);
        var rf = franja.rectTransform;
        rf.anchorMin = new Vector2(1, 0); rf.anchorMax = new Vector2(1, 1);
        rf.pivot = new Vector2(1, 0.5f);
        rf.sizeDelta = new Vector2(8, 0);
        rf.anchoredPosition = Vector2.zero;

        var titulo = UIFabrica.Texto(lateral.transform, "Titulo", "SCRAP", 150, TextAnchor.UpperLeft, UIFabrica.Amarillo);
        titulo.fontStyle = FontStyle.Bold;
        UIFabrica.Colocar(titulo.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(70, -90), new Vector2(560, 180));
        var sub = UIFabrica.Texto(lateral.transform, "Subtitulo", "Desguace incremental  ·  WLS Studio", 26, TextAnchor.UpperLeft, UIFabrica.TextoClaro);
        UIFabrica.Colocar(sub.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(76, -265), new Vector2(560, 40));

        // Botones principales
        panelBotones = new GameObject("Botones", typeof(RectTransform));
        panelBotones.transform.SetParent(lateral.transform, false);
        UIFabrica.Colocar((RectTransform)panelBotones.transform, new Vector2(0, 0.5f), new Vector2(0, 1), new Vector2(70, 40), new Vector2(460, 420));
        string[] textos = { "JUGAR", "CONTROLES", "CRÉDITOS", "SALIR" };
        UnityEngine.Events.UnityAction[] acciones = { Jugar, () => Mostrar(panelControles), () => Mostrar(panelCreditos), ScrapGame.Salir };
        for (int i = 0; i < textos.Length; i++)
        {
            var b = UIFabrica.Boton(panelBotones.transform, "Boton_" + textos[i], textos[i], 32, acciones[i]);
            UIFabrica.Colocar((RectTransform)b.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -i * 95), new Vector2(460, 78));
        }

        var version = UIFabrica.Texto(lateral.transform, "Version", "Prototipo v0.1 · Unity 6", 18, TextAnchor.LowerLeft, UIFabrica.TextoApagado);
        UIFabrica.Colocar(version.rectTransform, new Vector2(0, 0), new Vector2(0, 0), new Vector2(76, 30), new Vector2(500, 30));

        panelControles = CrearVentana(raiz, "Panel_Controles", "CONTROLES",
            "WASD — moverse\nRatón — mirar\nShift — correr\nEspacio — saltar\n" +
            "E — usar botones, terminal, coger y soltar piezas\nMantener E — desmontar una pieza\n" +
            "Clic izquierdo — lanzar la pieza que llevas\n1 · 2 · 3 · 4 — cambiar de herramienta\nF1 — mostrar/ocultar ayuda\nEsc — pausa\n\n" +
            "<b>Cómo se juega</b>\n1. Pulsa el botón VERDE del mando: la grúa trae un coche.\n" +
            "2. Desmonta cada pieza con su herramienta (llave → ruedas, martillo → retrovisores,\n    cizalla → escape, amoladora → capó).\n" +
            "3. Lleva o lanza las piezas a la báscula y pulsa su botón para vender.\n" +
            "4. Gasta los créditos en la terminal del taller.\n5. Botón ROJO: la grúa se lleva el coche.");
        panelCreditos = CrearVentana(raiz, "Panel_Creditos", "CRÉDITOS",
            "SCRAP\nUn juego de WLS Studio\n\nDiseño, modelado 3D y desarrollo: Mario García\n\n" +
            "Hecho con Unity 6 (URP)\nModelos creados en Autodesk Maya");
    }

    GameObject CrearVentana(Transform raiz, string nombre, string titulo, string cuerpo)
    {
        var caja = UIFabrica.Panel(raiz, nombre, UIFabrica.FondoOscuro);
        UIFabrica.Colocar(caja.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 0.5f), new Vector2(-260, 0), new Vector2(1100, 800));
        var t = UIFabrica.Texto(caja.transform, "Titulo", titulo, 48, TextAnchor.UpperLeft, UIFabrica.Amarillo);
        UIFabrica.Colocar(t.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -25), new Vector2(900, 70));
        var c = UIFabrica.Texto(caja.transform, "Cuerpo", cuerpo, 24, TextAnchor.UpperLeft, UIFabrica.TextoClaro);
        c.supportRichText = true;
        UIFabrica.Colocar(c.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -110), new Vector2(1020, 580));
        var b = UIFabrica.Boton(caja.transform, "Boton_Volver", "VOLVER", 28, () => caja.gameObject.SetActive(false));
        UIFabrica.Colocar((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(320, 66));
        caja.gameObject.SetActive(false);
        return caja.gameObject;
    }

    void Mostrar(GameObject panel)
    {
        panelControles.SetActive(panel == panelControles);
        panelCreditos.SetActive(panel == panelCreditos);
    }

    void Jugar()
    {
        SceneManager.LoadScene(escenaJuego);
    }
}
