# SCRAP — WLS Studio

Juego incremental de desguace en primera persona hecho con **Unity 6 (6000.6.x) + URP**.

La grúa trae coches desde detrás del muro, tú desmontas sus piezas con la herramienta correcta,
las llevas a la báscula, las vendes y con los créditos compras herramientas y mejoras en el taller.

## Cómo abrir el proyecto

1. Clona el repositorio (o descárgalo en ZIP desde GitHub).
2. Junto a la carpeta del proyecto debe estar la carpeta `FBX` con los modelos:
   ```
   WLS_Scrap/
   ├── FBX/            ← los 11 modelos Scrap_Modelo3D_*.fbx
   └── SCRAP_Unity/    ← este repositorio
   ```
   (Los modelos ya importados también están dentro de `Assets/SCRAP/Modelos`, así que el juego funciona aunque no tengas la carpeta `FBX`.)
3. Abre `SCRAP_Unity` con **Unity Hub → Add → Add project from disk**.
4. En Unity, menú superior **SCRAP**:
   - **1. Importar modelos FBX** – copia los FBX de `../FBX` al proyecto.
   - **2. Construir escenas (menú y juego)** – crea `SCRAP_Menu` y `SCRAP_Juego` con todo colocado.
   - **3. Crear build de Windows** – genera `../Build/SCRAP.exe`.
   - **Hacer todo** – los tres pasos seguidos.
5. Para probar en el editor abre `Assets/SCRAP/Escenas/SCRAP_Menu.unity` y pulsa **Play**.

## Controles

| Tecla | Acción |
|---|---|
| WASD / ratón | Moverse / mirar |
| Shift / Espacio | Correr / saltar |
| E | Usar botones y terminal, coger y soltar piezas |
| Mantener E | Desmontar la pieza que miras |
| Clic izquierdo | Lanzar la pieza que llevas |
| 1 · 2 · 3 · 4 | Llave inglesa · Martillo · Cizalla · Amoladora |
| F1 / Esc | Ayuda / pausa |

## Bucle de juego

1. **Botón VERDE** del mando → la grúa gira 180º, coge un coche detrás del muro y lo deja en la bahía.
2. **Desmontar**: llave → ruedas, martillo → retrovisores, cizalla → escape, amoladora → capó.
3. **Báscula**: deja o lanza las piezas encima y pulsa su botón rojo. 40 kg máx., 4 CR/kg.
4. **Terminal del taller** (dentro del almacén): compra herramientas y 6 mejoras de 3 niveles.
5. **Botón ROJO** → la grúa se lleva el coche (bonus si no le queda ninguna pieza).

## Estructura del código (`Assets/SCRAP`)

| Archivo | Qué hace |
|---|---|
| `Scripts/ScrapGame.cs` | Gestor: créditos, herramientas, mejoras, pausa, tienda |
| `Scripts/JugadorFPS.cs` | Movimiento, cámara, interacción, cargar/lanzar piezas |
| `Scripts/Grua.cs`, `BotonMando.cs` | Grúa que trae y retira coches |
| `Scripts/Coche.cs`, `PiezaCoche.cs` | Piezas desmontables y sus masas (GDD) |
| `Scripts/Bascula.cs`, `BotonVenta.cs` | Pesar y vender |
| `Scripts/TerminalTienda.cs` | Abre la tienda |
| `Scripts/HUDJuego.cs`, `MenuPrincipal.cs`, `UIFabrica.cs` | Interfaz (uGUI creada por código) |
| `Scripts/Entrada.cs` | Teclado/ratón (Input System nuevo o antiguo) |
| `Editor/ConstructorSCRAP.cs` | Menú SCRAP: importar, montar escenas y build |

El balance (precios, capacidad de la báscula, mejoras) se cambia en el **Inspector** del objeto
`GestorJuego` → componente **Scrap Game** dentro de la escena `SCRAP_Juego`.

## Tablero de tareas

Trello: https://trello.com/b/TsbSHq5Z/scrap-wls-studio
