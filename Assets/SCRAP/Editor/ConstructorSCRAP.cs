// SCRAP - WLS Studio
// ConstructorSCRAP.cs (solo Editor): añade el menú "SCRAP" arriba en Unity.
//   SCRAP > 1. Importar modelos FBX      -> copia los FBX de la carpeta ../../FBX al proyecto
//   SCRAP > 2. Construir escenas          -> crea SCRAP_Menu y SCRAP_Juego con todo colocado
//   SCRAP > 3. Crear build de Windows     -> genera el .exe en la carpeta Build
//   SCRAP > Hacer todo                    -> los tres pasos seguidos
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ConstructorSCRAP
{
    const string RutaModelos = "Assets/SCRAP/Modelos";
    const string RutaEscenas = "Assets/SCRAP/Escenas";
    const string EscenaMenu = RutaEscenas + "/SCRAP_Menu.unity";
    const string EscenaJuego = RutaEscenas + "/SCRAP_Juego.unity";

    static string CarpetaFBX => Path.GetFullPath(Path.Combine(Application.dataPath, "../../FBX"));
    static string RutaBuild => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Build/SCRAP.exe"));

    // ------------------------------------------------------------------
    [MenuItem("SCRAP/1. Importar modelos FBX", priority = 1)]
    public static void ImportarModelos()
    {
        if (!Directory.Exists(CarpetaFBX))
        {
            EditorUtility.DisplayDialog("SCRAP", "No encuentro la carpeta de FBX:\n" + CarpetaFBX +
                "\n\nDebe estar junto a la carpeta del proyecto (WLS_Scrap/FBX).", "OK");
            return;
        }
        Directory.CreateDirectory(RutaModelos);
        foreach (var f in Directory.GetFiles(CarpetaFBX, "*.fbx"))
            File.Copy(f, Path.Combine(RutaModelos, Path.GetFileName(f)), true);
        AssetDatabase.Refresh();

        foreach (var f in Directory.GetFiles(RutaModelos, "*.fbx"))
        {
            string ruta = f.Replace('\\', '/');
            var mi = AssetImporter.GetAtPath(ruta) as ModelImporter;
            if (mi == null) continue;
            mi.isReadable = true;            // necesario para los MeshCollider en la build
            mi.preserveHierarchy = true;     // mantiene los nombres de grupo de Maya
            mi.importCameras = false;
            mi.importLights = false;
            mi.importAnimation = false;
            mi.animationType = ModelImporterAnimationType.None;
            mi.useFileScale = true;          // Maya trabaja en cm -> Unity en m
            // Los coches llevan sus MeshCollider ya en el modelo: así Unity los "cocina"
            // al hacer la build (Prebake Collision Meshes) y no en mitad de la partida
            // cada vez que la grúa trae un coche.
            string n = Path.GetFileNameWithoutExtension(ruta);
            mi.addCollider = n.EndsWith("utilitario") || n.EndsWith("sedan") || n.EndsWith("furgoneta") || n.EndsWith("todoterreno");
            mi.SaveAndReimport();
        }
        Debug.Log("[SCRAP] Modelos importados en " + RutaModelos);
    }

    static GameObject Modelo(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(RutaModelos + "/Scrap_Modelo3D_" + nombre + ".fbx");
    }

    static GameObject Instanciar(string nombre)
    {
        var m = Modelo(nombre);
        if (m == null) { Debug.LogError("[SCRAP] Falta el modelo " + nombre); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(m);
        PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        return go;
    }

    static Transform Buscar(GameObject raiz, string nombre) => raiz == null ? null : Utilidades.BuscarHijo(raiz.transform, nombre);

    static void Colocar(GameObject go, Transform marcador)
    {
        if (go == null || marcador == null) return;
        go.transform.SetPositionAndRotation(marcador.position, marcador.rotation);
    }

    // Todo lo que comparten el menú y la partida
    class Mundo
    {
        public GameObject entorno, grua, mando, bascula, almacen, montanas;
        public Transform Marca(string n) => Buscar(entorno, n);
    }

    static Mundo CrearMundo()
    {
        var w = new Mundo();
        w.entorno = Instanciar("entorno");
        w.grua = Instanciar("grua");
        w.mando = Instanciar("mando");
        w.bascula = Instanciar("bascula");
        w.almacen = Instanciar("almacen");
        w.montanas = Instanciar("montanas");

        Colocar(w.grua, w.Marca("Socket_Grua"));
        Colocar(w.mando, w.Marca("Socket_Mando"));
        Colocar(w.bascula, w.Marca("Socket_Bascula"));
        Colocar(w.almacen, w.Marca("Socket_Almacen"));

        // Cada montaña va a su marcador
        var neum = Buscar(w.montanas, "Montana_Neumaticos");
        var chat = Buscar(w.montanas, "Montana_Chatarra");
        var mn = w.Marca("Socket_Neumaticos");
        var mc = w.Marca("Socket_Chatarra");
        if (neum != null && mn != null) neum.position = mn.position;
        if (chat != null && mc != null) chat.position = mc.position;

        foreach (var go in new[] { w.entorno, w.grua, w.mando, w.bascula, w.almacen, w.montanas })
        {
            if (go == null) continue;
            Utilidades.AnadirColliders(go, false);
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        }
        // La grúa se mueve: no puede ser estática
        if (w.grua != null)
            foreach (var t in w.grua.GetComponentsInChildren<Transform>())
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);

        // Luz del sol
        var sol = Object.FindAnyObjectByType<Light>();
        if (sol == null) sol = new GameObject("Sol").AddComponent<Light>();
        sol.name = "Sol";
        sol.type = LightType.Directional;
        sol.intensity = 1.4f;
        sol.color = new Color(1f, 0.95f, 0.86f);
        sol.shadows = LightShadows.Soft;
        sol.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        RenderSettings.ambientIntensity = 1.1f;
        return w;
    }

    // ------------------------------------------------------------------
    [MenuItem("SCRAP/2. Construir escenas (menú y juego)", priority = 2)]
    public static void ConstruirEscenas()
    {
        if (Modelo("entorno") == null) ImportarModelos();
        if (Modelo("entorno") == null) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Directory.CreateDirectory(RutaEscenas);

        ConstruirEscenaMenu();
        ConstruirEscenaJuego();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(EscenaMenu, true),
            new EditorBuildSettingsScene(EscenaJuego, true),
        };
        PlayerSettings.companyName = "WLS Studio";
        PlayerSettings.productName = "SCRAP";
        PlayerSettings.bakeCollisionMeshes = true; // colisiones precalculadas en la build

        EditorSceneManager.OpenScene(EscenaMenu);
        Debug.Log("[SCRAP] Escenas creadas: " + EscenaMenu + " y " + EscenaJuego);
    }

    static void ConstruirEscenaMenu()
    {
        var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var w = CrearMundo();

        var cam = Camera.main;
        cam.gameObject.AddComponent<CamaraMenu>();
        cam.farClipPlane = 500f;

        new GameObject("MenuPrincipal").AddComponent<MenuPrincipal>();
        EditorSceneManager.SaveScene(escena, EscenaMenu);
    }

    static void ConstruirEscenaJuego()
    {
        var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var w = CrearMundo();

        // Quitamos la cámara por defecto: el jugador trae la suya
        if (Camera.main != null) Object.DestroyImmediate(Camera.main.gameObject);

        // ---- Gestor del juego + HUD ----
        var gestor = new GameObject("GestorJuego");
        var juego = gestor.AddComponent<ScrapGame>();
        juego.cochesPrefab = new[] { Modelo("utilitario"), Modelo("sedan"), Modelo("furgoneta"), Modelo("todoterreno") };
        juego.herramientasPrefab = Modelo("herramientas");
        var hud = gestor.AddComponent<HUDJuego>();

        // ---- Grúa ----
        var grua = w.grua.AddComponent<Grua>();
        grua.giro = Buscar(w.grua, "Giro");
        grua.iman = Buscar(w.grua, "Iman");
        grua.cableOriginal = Buscar(w.grua, "Cable");
        grua.puntoBahia = w.Marca("Punto_Bahia");
        // Las partes que se mueven no llevan collider (así no empujan al jugador)
        foreach (var c in grua.iman.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
        if (grua.cableOriginal != null)
            foreach (var c in grua.cableOriginal.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);

        // ---- Mando ----
        var verde = Buscar(w.mando, "Boton_Verde");
        var rojo = Buscar(w.mando, "Boton_Rojo");
        if (verde != null) { var b = verde.gameObject.AddComponent<BotonMando>(); b.accion = BotonMando.Accion.TraerCoche; b.grua = grua; }
        if (rojo != null) { var b = rojo.gameObject.AddComponent<BotonMando>(); b.accion = BotonMando.Accion.RetirarCoche; b.grua = grua; }

        // ---- Báscula ----
        var bascula = w.bascula.AddComponent<Bascula>();
        bascula.plataforma = Buscar(w.bascula, "Plataforma");
        var bv = Buscar(w.bascula, "Boton_Venta");
        if (bv != null) bv.gameObject.AddComponent<BotonVenta>().bascula = bascula;
        var pantalla = Buscar(w.bascula, "Pantalla");
        if (pantalla != null) pantalla.gameObject.AddComponent<BotonVenta>().bascula = bascula;
        hud.bascula = bascula;

        // ---- Terminal del taller ----
        foreach (var n in new[] { "Terminal_Taller", "Pantalla_Taller" })
        {
            var t = Buscar(w.almacen, n);
            if (t != null) t.gameObject.AddComponent<TerminalTienda>();
        }

        // ---- Jugador ----
        var jugador = new GameObject("Jugador");
        jugador.layer = 2; // Ignore Raycast
        var cc = jugador.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0, 0.9f, 0);
        cc.stepOffset = 0.4f; cc.slopeLimit = 50f;
        var camGo = new GameObject("CamaraJugador");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(jugador.transform, false);
        camGo.transform.localPosition = new Vector3(0, 1.65f, 0);
        var cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.03f;
        cam.farClipPlane = 500f;
        cam.fieldOfView = 70f;
        camGo.AddComponent<AudioListener>();
        var fps = jugador.AddComponent<JugadorFPS>();
        fps.camara = cam;

        var spawn = w.Marca("Spawn_Jugador");
        if (spawn != null)
        {
            jugador.transform.position = spawn.position + Vector3.up * 0.1f;
            jugador.transform.rotation = Quaternion.Euler(0f, spawn.eulerAngles.y, 0f);
        }
        else jugador.transform.position = new Vector3(0f, 0.1f, 10f);

        EditorSceneManager.SaveScene(escena, EscenaJuego);
    }

    // ------------------------------------------------------------------
    [MenuItem("SCRAP/3. Crear build de Windows", priority = 3)]
    public static void CrearBuild()
    {
        if (!File.Exists(EscenaMenu) || !File.Exists(EscenaJuego)) ConstruirEscenas();
        Directory.CreateDirectory(Path.GetDirectoryName(RutaBuild));
        var opciones = new BuildPlayerOptions
        {
            scenes = new[] { EscenaMenu, EscenaJuego },
            locationPathName = RutaBuild,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var informe = BuildPipeline.BuildPlayer(opciones);
        var r = informe.summary.result;
        Debug.Log("[SCRAP] Build: " + r + " -> " + RutaBuild + " (" + informe.summary.totalErrors + " errores)");
        if (!Application.isBatchMode)
        {
            if (r == UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorUtility.RevealInFinder(RutaBuild);
            else EditorUtility.DisplayDialog("SCRAP", "La build ha fallado. Mira la consola.", "OK");
        }
    }

    [MenuItem("SCRAP/Hacer todo (importar + escenas + build)", priority = 20)]
    public static void HacerTodo()
    {
        ImportarModelos();
        ConstruirEscenas();
        CrearBuild();
    }

    // ------------------------------------------------------------------
    // Trucos para probar el juego rápido (solo funcionan con Play pulsado)
    [MenuItem("SCRAP/Trucos (en Play)/+1000 créditos", priority = 40)]
    static void TrucoCreditos()
    {
        if (!Application.isPlaying || ScrapGame.Instancia == null) return;
        ScrapGame.Instancia.SumarCreditos(1000);
    }

    [MenuItem("SCRAP/Trucos (en Play)/Desbloquear todas las herramientas", priority = 41)]
    static void TrucoHerramientas()
    {
        if (!Application.isPlaying || ScrapGame.Instancia == null) return;
        for (int i = 0; i < 4; i++) ScrapGame.Instancia.tieneHerramienta[i] = true;
    }

    [MenuItem("SCRAP/Trucos (en Play)/Grúa: traer coche", priority = 42)]
    static void TrucoTraer()
    {
        if (!Application.isPlaying) return;
        var g = Object.FindAnyObjectByType<Grua>();
        if (g != null) g.TraerCoche();
    }

    [MenuItem("SCRAP/Trucos (en Play)/Grúa: retirar coche", priority = 43)]
    static void TrucoRetirar()
    {
        if (!Application.isPlaying) return;
        var g = Object.FindAnyObjectByType<Grua>();
        if (g != null) g.RetirarCoche();
    }

    [MenuItem("SCRAP/Trucos (en Play)/Desmontar todas las piezas del coche", priority = 44)]
    static void TrucoDesmontar()
    {
        if (!Application.isPlaying) return;
        var g = Object.FindAnyObjectByType<Grua>();
        if (g == null || g.CocheEnBahia == null) return;
        foreach (var p in g.CocheEnBahia.piezas)
            if (p != null && !p.suelta) p.DesmontarYSoltar();
    }
}
