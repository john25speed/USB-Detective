@echo off
cd /d "%~dp0"
set "CSC=%windir%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
"%CSC%" /nologo /target:winexe /optimize+ /win32icon:ok.ico /resource:ok.ico,ok /resource:warn.ico,warn /out:USB-Detective.exe Language.cs Devices.cs Detector.cs Window.cs
if errorlevel 1 exit /b 1
"%CSC%" /nologo /out:Tests.exe Language.cs Devices.cs Detector.cs Tests.cs
if errorlevel 1 exit /b 1
Tests.exe
