@echo off
echo ===========================================
echo    COMPILANDO APLICACION DE VENTAS AUTO
echo ===========================================
echo.

echo 1. Limpiando proyecto anterior...
dotnet clean --configuration Release
if exist "Release\VentasAutomoviles" rmdir /s /q "Release\VentasAutomoviles"

echo.
echo 2. Restaurando dependencias...
dotnet restore

echo.
echo 3. Compilando aplicacion Release...
dotnet build --configuration Release
if errorlevel 1 (
    echo ERROR: Falló la compilación
    pause
    exit /b 1
)

echo.
echo 4. Generando ejecutable independiente...
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output ".\Release\VentasAutomoviles" -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
if errorlevel 1 (
    echo ERROR: Falló la generación del ejecutable
    pause
    exit /b 1
)

echo.
echo 5. Limpiando archivos innecesarios...
del "Release\VentasAutomoviles\*.pdb" 2>nul

echo.
echo 6. Copiando archivos de documentación...
copy "README.md" "Release\VentasAutomoviles\" /Y >nul
copy "Release\IniciarApp.bat" "Release\VentasAutomoviles\" /Y >nul

echo.
echo ===========================================
echo    ? COMPILACION COMPLETADA EXITOSAMENTE!
echo ===========================================
echo.
echo Tu aplicacion actualizada esta lista en:
echo Release\VentasAutomoviles\VentasAutomoviles.exe
echo.
echo Cambios aplicados en esta versión:
echo ? Nombre cambiado para evitar conflictos
echo ? Compatible con sistemas con Autodesk
echo ? Interfaz mejorada
echo.
echo La base de datos existente se mantiene intacta.
echo.
pause