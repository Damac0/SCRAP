// SCRAP - WLS Studio
// UIFabrica.cs: crea por código los elementos de interfaz (uGUI) con el mismo estilo:
// paneles, textos y botones. Así el menú y el HUD no dependen de prefabs.
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class UIFabrica
{
    // Paleta del juego (amarillo industrial sobre gris oscuro)
    public static readonly Color Amarillo = new Color(1f, 0.78f, 0.12f);
    public static readonly Color FondoOscuro = new Color(0.08f, 0.09f, 0.1f, 0.88f);
    public static readonly Color FondoMedio = new Color(0.16f, 0.17f, 0.19f, 0.95f);
    public static readonly Color TextoClaro = new Color(0.93f, 0.93f, 0.9f);
    public static readonly Color TextoApagado = new Color(0.6f, 0.6f, 0.58f);
    public static readonly Color Rojo = new Color(0.85f, 0.25f, 0.2f);

    static Font fuente;
    public static Font Fuente
    {
        get
        {
            if (fuente == null) fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return fuente;
        }
    }

    public static Canvas CrearCanvas(string nombre, int orden)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = orden;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        AsegurarEventSystem();
        return canvas;
    }

    public static void AsegurarEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }

    // Coloca un RectTransform: anclas (0..1), pivote, posición y tamaño en píxeles de referencia
    public static RectTransform Colocar(RectTransform rt, Vector2 ancla, Vector2 pivote, Vector2 pos, Vector2 tam)
    {
        rt.anchorMin = ancla;
        rt.anchorMax = ancla;
        rt.pivot = pivote;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        return rt;
    }

    // Hace que ocupe todo el padre
    public static RectTransform Estirar(RectTransform rt, float margen = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(margen, margen);
        rt.offsetMax = new Vector2(-margen, -margen);
        return rt;
    }

    public static Image Panel(Transform padre, string nombre, Color color)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(padre, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false; // solo los botones reciben clics (menos trabajo para el EventSystem)
        return img;
    }

    public static Text Texto(Transform padre, string nombre, string texto, int tam, TextAnchor alineacion, Color color)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Text), typeof(Shadow));
        go.transform.SetParent(padre, false);
        var t = go.GetComponent<Text>();
        t.font = Fuente;
        t.text = texto;
        t.fontSize = tam;
        t.alignment = alineacion;
        t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        var s = go.GetComponent<Shadow>();
        s.effectColor = new Color(0, 0, 0, 0.75f);
        s.effectDistance = new Vector2(2, -2);
        return t;
    }

    public static Button Boton(Transform padre, string nombre, string texto, int tamTexto, UnityEngine.Events.UnityAction alPulsar)
    {
        var img = Panel(padre, nombre, FondoMedio);
        var go = img.gameObject;
        img.raycastTarget = true;
        var b = go.AddComponent<Button>();
        var colores = b.colors;
        colores.normalColor = Color.white;
        colores.highlightedColor = new Color(1f, 0.9f, 0.6f);
        colores.pressedColor = Amarillo;
        colores.selectedColor = Color.white;
        colores.disabledColor = new Color(1f, 1f, 1f, 0.35f);
        b.colors = colores;
        b.targetGraphic = img;
        if (alPulsar != null) b.onClick.AddListener(alPulsar);

        // Borde amarillo a la izquierda
        var borde = Panel(go.transform, "Borde", Amarillo);
        var rb = borde.rectTransform;
        rb.anchorMin = new Vector2(0, 0); rb.anchorMax = new Vector2(0, 1);
        rb.pivot = new Vector2(0, 0.5f);
        rb.sizeDelta = new Vector2(6, 0);
        rb.anchoredPosition = Vector2.zero;
        borde.raycastTarget = false;

        var t = Texto(go.transform, "Texto", texto, tamTexto, TextAnchor.MiddleCenter, TextoClaro);
        Estirar(t.rectTransform);
        return b;
    }
}
