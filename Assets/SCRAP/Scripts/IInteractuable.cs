// SCRAP - WLS Studio
// Cualquier objeto con el que el jugador puede interactuar mirando y pulsando E.
public interface IInteractuable
{
    // Texto que aparece en pantalla al mirar el objeto
    string Texto(JugadorFPS jugador);
    // Segundos que hay que mantener E (0 = pulsación simple)
    float TiempoMantener(JugadorFPS jugador);
    // Si ahora mismo se puede usar
    bool PuedeInteractuar(JugadorFPS jugador);
    // Acción al completar la interacción
    void Interactuar(JugadorFPS jugador);
}
