// SCRAP - WLS Studio
// Funciones de ayuda: buscar hijos por nombre y calcular límites de modelos.
using UnityEngine;

public static class Utilidades
{
    // Busca un hijo por nombre exacto en toda la jerarquía
    public static Transform BuscarHijo(Transform raiz, string nombre)
    {
        if (raiz == null) return null;
        if (raiz.name == nombre) return raiz;
        foreach (Transform h in raiz)
        {
            var r = BuscarHijo(h, nombre);
            if (r != null) return r;
        }
        return null;
    }

    // Caja que envuelve todos los renderers de un objeto (en coordenadas de mundo)
    public static Bounds Limites(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }

    // Añade MeshCollider a cada malla del objeto (si no tiene ya un collider)
    public static void AnadirColliders(GameObject go, bool convexo)
    {
        foreach (var mf in go.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh == null) continue;
            var mc = mf.GetComponent<MeshCollider>();
            if (mc == null)
            {
                if (mf.GetComponent<Collider>() != null) continue;
                mc = mf.gameObject.AddComponent<MeshCollider>();
            }
            mc.sharedMesh = mf.sharedMesh;
            mc.convex = convexo;
        }
    }
}
