@echo off
title UrDU Yoshlar Ittifoqi — Volontyorlar Platformasi Serveri
cd /d "%~dp0"
echo Server ishga tushirilmoqda...
echo Foydalanuvchi portali: http://localhost:8080
echo Admin paneli         : http://localhost:8081
start "" http://localhost:8080
start "" http://localhost:8081
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "server\run-server.ps1" -ClientPort 8080 -AdminPort 8081
