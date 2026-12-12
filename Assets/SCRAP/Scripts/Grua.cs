// SCRAP - WLS Studio
// Grua.cs: la grúa trae los coches desde detrás del muro (zona oculta) hasta la bahía
// y se los lleva cuando has terminado. Gira la parte "Giro" 180º sobre su eje
// y sube/baja el imán. El cable se dibuja con un LineRenderer.
using System.Collections;
using UnityEngine;

public class Grua : MonoBehaviour
{
    [Header("Partes del modelo (las asigna el constructor)")]
    public Transform giro;
    public Transform iman;
    public Transform cableOriginal;
    public Transform puntoBahia;

    [Header("Ajustes")]
    public float velocidadGiro = 40f;     // grados por segundo
    public float velocidadIman = 1.2f;    // metros por segundo
    public float alturaTransporte = 0.9f; // cuánto sube el imán para pasar por encima del muro

    public bool Ocupada { get; private set; }
    public Coche CocheEnBahia { get; private set; }
    public string Estado { get; private set; } = "Lista";

    Vector3 pivote;
    float yReposoIman;
    float desplazamiento;
    LineRenderer linea;
    Vector3 cableArribaLocal;   // punto alto del cable, en el espacio de Giro
    Vector3 imanArribaLocal;    // punto alto del imán, en el espacio del imán
    float alturaSuelo;

    float FactorVel => ScrapGame.Instancia != null ? ScrapGame.Instancia.FactorVelocidadGrua : 1f;

    void Start()
    {
        pivote = transform.position;
        yReposoIman = iman.position.y;
        alturaSuelo = puntoBahia != null ? puntoBahia.position.y : 0f;

        var bi = Utilidades.Limites(iman.gameObject);
        imanArribaLocal = iman.InverseTransformPoint(new Vector3(bi.center.x, bi.max.y, bi.center.z));

        if (cableOriginal != null)
        {
            var bc = Utilidades.Limites(cableOriginal.gameObject);
            cableArribaLocal = giro.InverseTransformPoint(new Vector3(bc.center.x, bc.max.y, bc.center.z));
            var r = cableOriginal.GetComponentInChildren<Renderer>();
            linea = gameObject.AddComponent<LineRenderer>();
            linea.positionCount = 2;
            linea.startWidth = linea.endWidth = 0.06f;
            if (r != null) linea.sharedMaterial = r.sharedMaterial;
            foreach (var rr in cableOriginal.GetComponentsInChildren<Renderer>()) rr.enabled = false;
        }
        ActualizarCable();
    }

    // El cable solo se redibuja mientras la grúa se mueve
    void LateUpdate()
    {
        if (Ocupada) ActualizarCable();
    }

    void ActualizarCable()
    {
        if (linea == null) return;
        linea.SetPosition(0, giro.TransformPoint(cableArribaLocal));
        linea.SetPosition(1, iman.TransformPoint(imanArribaLocal));
    }

    // ---------- Órdenes desde el mando ----------
    public bool PuedeTraer => !Ocupada && CocheEnBahia == null;
    public bool PuedeRetirar => !Ocupada && CocheEnBahia != null;

    public void TraerCoche()
    {
        if (PuedeTraer) StartCoroutine(RutinaTraer());
    }

    public void RetirarCoche()
    {
        if (PuedeRetirar) StartCoroutine(RutinaRetirar());
    }

    IEnumerator RutinaTraer()
    {
        Ocupada = true;
        var juego = ScrapGame.Instancia;
        var tipo = juego.SiguienteTipoCoche();
        Estado = "Buscando un " + Coche.NombreCoche[(int)tipo] + "...";

        yield return MoverIman(alturaTransporte);
        yield return Girar(180f);

        // Crear el coche colgado del imán (detrás del muro, fuera de la vista)
        var prefab = juego.cochesPrefab[(int)tipo];
        var go = Instantiate(prefab);
        go.name = "Coche_" + Coche.NombreCoche[(int)tipo];
        var coche = go.AddComponent<Coche>();
        coche.Configurar(tipo);
        coche.EnGrua = true;
        var bc = Utilidades.Limites(go);
        var bi = Utilidades.Limites(iman.gameObject);
        go.transform.position += new Vector3(bi.center.x - bc.center.x, bi.min.y - bc.max.y - 0.02f, bi.center.z - bc.center.z);
        go.transform.SetParent(iman, true);

        Estado = "Trayendo el coche...";
        yield return Girar(-180f);

        // Bajar hasta que las ruedas toquen el suelo de la bahía
        bc = Utilidades.Limites(go);
        float bajar = bc.min.y - alturaSuelo;
        yield return MoverIman(desplazamiento - bajar);

        go.transform.SetParent(null, true);
        coche.EnGrua = false;
        CocheEnBahia = coche;

        Estado = "Volviendo a posición";
        yield return MoverIman(0f);
        Estado = "Coche en la bahía";
        Ocupada = false;
        juego.Mensaje(Coche.NombreCoche[(int)tipo] + " listo para desguazar. Usa la herramienta correcta en cada pieza");
    }

    IEnumerator RutinaRetirar()
    {
        Ocupada = true;
        var juego = ScrapGame.Instancia;
        var coche = CocheEnBahia;
        Estado = "Recogiendo el coche...";

        // Bajar el imán hasta el techo del coche
        var bc = Utilidades.Limites(coche.gameObject);
        var bi = Utilidades.Limites(iman.gameObject);
        yield return MoverIman(desplazamiento - (bi.min.y - bc.max.y));

        coche.EnGrua = true;
        coche.transform.SetParent(iman, true);
        yield return MoverIman(alturaTransporte);

        Estado = "Llevándose el coche...";
        yield return Girar(180f);

        bool completo = coche.PiezasRestantes == 0;
        Destroy(coche.gameObject);
        CocheEnBahia = null;
        juego.cochesProcesados++;
        if (completo)
        {
            juego.SumarCreditos(juego.bonusCocheCompleto);
            juego.Mensaje("¡Coche desguazado entero! Bonus +" + juego.bonusCocheCompleto + " CR");
        }
        else juego.Mensaje("Coche retirado. Pulsa el botón VERDE para traer otro");

        yield return Girar(-180f);
        yield return MoverIman(0f);
        Estado = "Lista";
        Ocupada = false;
    }

    IEnumerator Girar(float grados)
    {
        float restante = Mathf.Abs(grados);
        float signo = Mathf.Sign(grados);
        while (restante > 0f)
        {
            float paso = Mathf.Min(restante, velocidadGiro * FactorVel * Time.deltaTime);
            giro.RotateAround(pivote, Vector3.up, paso * signo);
            restante -= paso;
            yield return null;
        }
    }

    // Mueve el imán a "objetivo" metros respecto a su altura de reposo (negativo = bajar)
    IEnumerator MoverIman(float objetivo)
    {
        while (!Mathf.Approximately(desplazamiento, objetivo))
        {
            desplazamiento = Mathf.MoveTowards(desplazamiento, objetivo, velocidadIman * FactorVel * Time.deltaTime);
            var p = iman.position;
            p.y = yReposoIman + desplazamiento;
            iman.position = p;
            yield return null;
        }
    }
}
