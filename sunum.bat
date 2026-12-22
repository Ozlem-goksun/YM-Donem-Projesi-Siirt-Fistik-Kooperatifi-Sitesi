@echo off
rem Siirt Fistigi - ders sunumunu acar: siteyi baslatir ve sunumu (sagda canli site) tarayicida acar. Kapatmak icin bu pencereyi kapatin.
cd /d "%~dp0"
start "" cmd /c "timeout /t 6 /nobreak >nul & start http://localhost:5278/sunum/"
dotnet run --project src\SiirtFistik.Web --launch-profile http
pause
