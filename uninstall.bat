@echo off
chcp 65001 > nul
echo ============================================
echo    TERMINAL RPG KALDIRMA
echo ============================================
echo.
echo Bu oyun sisteminize herhangi bir sey yuklemez.
echo Sadece asagidaki dosyalari silmeniz yeterlidir:
echo.
dir /b *.exe *.txt *.bat 2>nul
echo.
echo Dosyalari silmek istiyor musunuz? (E/H)
set /p choice=
if /i "%choice%"=="E" (
    del *.exe /q
    del *.txt /q
    del *.bat /q
    echo Dosyalar silindi.
) else (
    echo Islemiptal edildi.
)
echo.
pause