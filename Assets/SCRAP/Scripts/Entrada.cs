// SCRAP - WLS Studio
// Entrada.cs: lee teclado y ratón. Funciona tanto con el Input System nuevo
// como con el Input Manager antiguo, según lo que tenga activado el proyecto.
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public static class Entrada
{
    // Movimiento WASD (x = lateral, y = adelante)
    public static Vector2 Mover()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        float y = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
#else
        return Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
#endif
    }

    // Movimiento del ratón en "grados" aproximados por frame
    public static Vector2 Raton()
    {
#if ENABLE_INPUT_SYSTEM
        var m = Mouse.current;
        if (m == null) return Vector2.zero;
        return m.delta.ReadValue() * 0.1f;
#else
        return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 2f;
#endif
    }

#if ENABLE_INPUT_SYSTEM
    static bool Pulsada(Key key) { var k = Keyboard.current; return k != null && k[key].wasPressedThisFrame; }
    static bool Mantenida(Key key) { var k = Keyboard.current; return k != null && k[key].isPressed; }
#endif

    public static bool Interactuar()
    {
#if ENABLE_INPUT_SYSTEM
        return Pulsada(Key.E);
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    public static bool InteractuarMantenido()
    {
#if ENABLE_INPUT_SYSTEM
        return Mantenida(Key.E);
#else
        return Input.GetKey(KeyCode.E);
#endif
    }

    public static bool Saltar()
    {
#if ENABLE_INPUT_SYSTEM
        return Pulsada(Key.Space);
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    public static bool Correr()
    {
#if ENABLE_INPUT_SYSTEM
        return Mantenida(Key.LeftShift);
#else
        return Input.GetKey(KeyCode.LeftShift);
#endif
    }

    public static bool ClickIzquierdo()
    {
#if ENABLE_INPUT_SYSTEM
        var m = Mouse.current;
        return m != null && m.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    public static bool Pausa()
    {
#if ENABLE_INPUT_SYSTEM
        return Pulsada(Key.Escape);
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public static bool Ayuda()
    {
#if ENABLE_INPUT_SYSTEM
        return Pulsada(Key.F1);
#else
        return Input.GetKeyDown(KeyCode.F1);
#endif
    }

    // Devuelve 0..3 si se pulsa 1..4, o -1 si no
    public static int TeclaNumero()
    {
#if ENABLE_INPUT_SYSTEM
        if (Pulsada(Key.Digit1)) return 0;
        if (Pulsada(Key.Digit2)) return 1;
        if (Pulsada(Key.Digit3)) return 2;
        if (Pulsada(Key.Digit4)) return 3;
#else
        if (Input.GetKeyDown(KeyCode.Alpha1)) return 0;
        if (Input.GetKeyDown(KeyCode.Alpha2)) return 1;
        if (Input.GetKeyDown(KeyCode.Alpha3)) return 2;
        if (Input.GetKeyDown(KeyCode.Alpha4)) return 3;
#endif
        return -1;
    }
}
