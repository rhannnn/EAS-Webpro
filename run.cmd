@echo off
set "PATH=%ProgramFiles%\dotnet;%PATH%"
cd /d "%~dp0"
dotnet run
