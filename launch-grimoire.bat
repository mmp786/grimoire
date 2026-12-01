@echo off
title Grimoire
cd /d "C:\Users\mmp78\aphelion\projects\grimoire"

rem If the server is already running, just open the app.
curl -s -o nul --max-time 2 http://localhost:5000 && (
    start http://localhost:5000
    exit /b
)

echo Starting Grimoire dev server (minimized window)...
start "Grimoire server" /min cmd /c "dotnet run --project Grimoire\Grimoire.csproj & pause"

rem Wait until the server answers, then open the app.
:wait
ping -n 4 127.0.0.1 > nul
curl -s -o nul --max-time 2 http://localhost:5000 || goto wait
start http://localhost:5000
exit /b
