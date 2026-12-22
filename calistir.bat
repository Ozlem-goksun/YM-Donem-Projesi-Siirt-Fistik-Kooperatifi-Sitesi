@echo off
rem Siirt Fistigi Kooperatifi - siteyi baslatir. Kapatmak icin bu pencereyi kapatin.
cd /d "%~dp0"
start "" cmd /c "timeout /t 6 /nobreak >nul & start http://localhost:5278"
dotnet run --project src\SiirtFistik.Web --launch-profile http
pause
