# Almacenamiento de la base de datos SQLite (`VentasAutos.db`)

Este documento explica **dónde** se guarda el archivo de base de datos `VentasAutos.db` en la aplicación, **qué ruta se usa en Debug y en Release**, y **por qué** en desarrollo se utiliza la carpeta `LocalApplicationData`.

---

## 1. Resumen rápido

- **Nombre del archivo de base de datos**: `VentasAutos.db`
- **En Debug**: se guarda en  
  `%LocalAppData%\RegistroVentasAutos\VentasAutos.db`
- **En Release**: se guarda en  
  `<carpeta_del_ejecutable>\VentasAutos.db`  
  (es decir, junto al `.exe` publicado / single-file).
- **Ruta de respaldo (fallback)** si ocurre un error al configurar la BD:  
  `Mis Documentos\RegistroVentasAutos\VentasAutos.db`

La lógica de estas rutas está implementada en `AppDbContext.OnConfiguring`.

---

## 2. Comportamiento en modo Debug

En modo Debug la aplicación comprueba si el depurador está adjunto:

- Si `Debugger.IsAttached == true`:
  - Obtiene la ruta de **datos locales del usuario**:
    - `Environment.SpecialFolder.LocalApplicationData`
  - Crea (si no existe) la carpeta:
    - `...\RegistroVentasAutos\`
  - Construye la ruta final:
    - `...\RegistroVentasAutos\VentasAutos.db`
  - Configura EF Core con:

```csharp
optionsBuilder.UseSqlite($"Data Source={dbPath}");
```

En resumen, en Debug el archivo queda en una ubicación **escribible por el usuario actual**, separada del código fuente.

---

## 3. Comportamiento en modo Release

Cuando **no** hay depurador adjunto (modo Release / ejecución normal):

- Se usa `AppContext.BaseDirectory`:
  - Esta es la carpeta donde se encuentra el ejecutable.
  - Es compatible con despliegues tipo **single-file**.
- Se crea el directorio si no existe.
- Se guarda `VentasAutos.db` en esa misma carpeta:

```csharp
var exeDirectory = AppContext.BaseDirectory;
dbPath = Path.Combine(exeDirectory, "VentasAutos.db");
optionsBuilder.UseSqlite($"Data Source={dbPath}");
```

De esta forma, en producción la base de datos queda **junto a la aplicación**, lo que facilita:

- Copiar la carpeta de la app y llevarse también los datos.
- Hacer backups simples (copiar la carpeta entera).

---

## 4. Ruta de respaldo (fallback)

Si durante la configuración inicial de la base de datos se produce **algún error** (por ejemplo, problemas de permisos en la ruta principal), el contexto captura la excepción y usa una ruta de respaldo:

- Carpeta base: `Mis Documentos` del usuario.
- Subcarpeta: `RegistroVentasAutos`.
- Archivo: `VentasAutos.db`.

En código:

```csharp
var fallbackPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
    "RegistroVentasAutos",
    "VentasAutos.db"
);
optionsBuilder.UseSqlite($"Data Source={fallbackPath}");
```

Así la aplicación sigue siendo usable incluso si la ubicación principal falla.

---

## 5. ¿Por qué se usa `LocalApplicationData` en Debug?

Las razones principales para usar `LocalApplicationData` en desarrollo son:

- **Permisos de escritura seguros**
  - `LocalApplicationData` es una carpeta **por usuario** donde la aplicación tiene permisos de escritura sin necesidad de ser administrador.
  - Evita errores típicos como “Access denied” al intentar escribir en carpetas protegidas (`C:\Program Files`, raíz de disco, etc.).

- **Separar código fuente y datos**
  - Si la base de datos se guardara dentro de la carpeta del proyecto:
    - Podría subirse por error al control de versiones (Git).
    - Podría borrarse al limpiar la solución o al cambiar de rama.
  - Guardándola en `%LocalAppData%` se mantiene:
    - El **código** en la carpeta del proyecto.
    - Los **datos locales** en otra ubicación independiente.

- **Datos por usuario y por máquina**
  - Cada usuario de Windows tiene su propia carpeta `LocalAppData`.
  - Cada desarrollador puede tener su propia base de datos local sin interferir con otros usuarios de la misma máquina.

- **Comodidad al depurar**
  - Puedes borrar rápidamente el archivo `VentasAutos.db` en `%LocalAppData%` para “resetear” el estado de la aplicación sin tocar el código.
  - El código de `AppDbContext` se encarga de crear de nuevo la base con los datos iniciales (`HasData`).

---

## 6. Resumen visual de rutas

- **Debug**  
  `C:\Users\<TU_USUARIO>\AppData\Local\RegistroVentasAutos\VentasAutos.db`

- **Release**  
  `C:\Ruta\De\Tu\Aplicacion\Publicada\VentasAutos.db`

- **Fallback (si hay error)**  
  `C:\Users\<TU_USUARIO>\Documents\RegistroVentasAutos\VentasAutos.db`

---

## 7. Cómo localizar la BD en tu equipo

Dependiendo de cómo estés ejecutando la aplicación:

- **Si la ejecutas desde Visual Studio / Debug**:
  - Ir al Explorador de archivos.
  - Escribir en la barra:
    - `%LocalAppData%\RegistroVentasAutos\`
  - Deberías ver `VentasAutos.db`.

- **Si la ejecutas como app publicada (Release)**:
  - Ir a la carpeta donde está el `.exe` de `RegistroVentasAutos`.
  - Allí deberías encontrar `VentasAutos.db`.

Con este archivo puedes:

- Abrirlo con un explorador SQLite (por ejemplo, DB Browser for SQLite).
- Ver tablas (`Marcas`, `Vehiculos`, `Ventas`), datos iniciales y registros que vayas creando desde la app.


