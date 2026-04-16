# ?? Configuraci�n de Logos para Registro de Ventas de Autom�viles

## ?? Ubicaci�n de los Logos

Coloca tus archivos de logo en la carpeta `Resources` con los siguientes nombres:

- `toyota.png` - Logo de Toyota
- `mercedes.png` - Logo de Mercedes-Benz  
- `nissan.png` - Logo de Nissan
- `ford.png` - Logo de Ford (opcional)
- `chevrolet.png` - Logo de Chevrolet (opcional)
- `honda.png` - Logo de Honda (opcional)
- `bmw.png` - Logo de BMW (opcional)
- `volkswagen.png` - Logo de Volkswagen (opcional)

## ?? Colores Configurados por Marca

| Marca | Color Principal | Color del Texto |
|-------|----------------|-----------------|
| **Toyota** | Rojo `#EB0A1E` | Blanco |
| **Mercedes-Benz** | Gris Oscuro `#202020` | Blanco |
| **Nissan** | Rojo `#C21E56` | Blanco |
| **Ford** | Azul `#00338D` | Blanco |
| **Chevrolet** | Dorado `#FCB514` | Negro |
| **Honda** | Rojo `#CC0000` | Blanco |
| **BMW** | Azul `#007BBF` | Blanco |
| **Volkswagen** | Azul `#004494` | Blanco |

## ?? Instrucciones para Agregar Logos

1. **Guarda las imagenes** en la carpeta `Resources` del proyecto
2. **Nombres exactos** requeridos (con extension .png)
3. **Tamaño recomendado**: Las imagenes se redimensionaron automaticamente a maximo 120x80 pixeles
4. **Formatos soportados**: PNG (recomendado), JPG, JPEG, BMP, GIF

## ?? Personalizaci�n Adicional

### Para cambiar colores:
Edita el metodo `ConfigurarBotonMarca()` en `Form1.cs`, seccion del switch para cada marca.

### Para agregar nuevas marcas:
1. Agrega la marca en la base de datos (archivo `AppDbContext.cs`)
2. Agrega un nuevo case en el switch de `ConfigurarBotonMarca()`
3. Coloca el logo correspondiente en la carpeta Resources

### Ejemplo de configuraci�n personalizada:
```csharp
case "nueva-marca":
    boton.BackColor = Color.FromArgb(255, 100, 50); // Color personalizado
    boton.ForeColor = Color.White;
    boton.FlatAppearance.BorderColor = Color.FromArgb(200, 80, 40);
    CargarLogoMarca(boton, "nueva-marca.png");
    break;
```

## ?? Resultado Final

Los botones mostraron:
- ? Logo de la marca (si existe el archivo)
- ? Nombre de la marca en la parte inferior
- ? Colores corporativos de cada marca
- ? Efectos hover al pasar el mouse
- ? Bordes y estilos profesionales

