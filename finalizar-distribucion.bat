@echo off
echo ===========================================
echo    PREPARANDO DISTRIBUCION FINAL
echo ===========================================
echo.

echo 1. Copiando archivos adicionales...
copy "README.md" "Release\RegistroVentasAutos\" /Y
copy "Release\IniciarApp.bat" "Release\RegistroVentasAutos\" /Y

echo.
echo 2. Eliminando archivos de desarrollo...
del "Release\RegistroVentasAutos\*.pdb" /Q 2>nul

echo.
echo ===========================================
echo    DISTRIBUCION LISTA!
echo ===========================================
echo.
echo Tu aplicacion completa esta en:
echo Release\RegistroVentasAutos\
echo.
echo Archivos incluidos:
echo - RegistroVentasAutos.exe (aplicacion principal)
echo - Resources\ (logos de marcas)
echo - README.md (instrucciones)
echo - IniciarApp.bat (lanzador opcional)
echo.
echo La base de datos VentasAutos.db se creara 
echo automaticamente al ejecutar por primera vez.
echo.
echo ¡Listo para distribuir!
echo.
pause