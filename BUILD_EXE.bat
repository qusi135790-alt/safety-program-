@echo off
setlocal
cd /d "%~dp0"
set "CSC="
if exist "%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not defined CSC if exist "%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not defined CSC goto nocsc
if not exist "Safety Program PLUS.html" goto missing
if not exist "launcher.cs" goto missing
if not exist "SP_icon.ico" goto missing
echo Building Safety_Program.exe ...
"%CSC%" /nologo /target:winexe /out:Safety_Program.exe /win32icon:SP_icon.ico /r:System.Windows.Forms.dll /resource:"Safety Program PLUS.html",SafetyPage launcher.cs
if not exist Safety_Program.exe goto failed
echo.
echo SUCCESS: Safety_Program.exe was created in this folder.
goto end
:nocsc
echo ERROR: the .NET Framework 4 compiler was not found on this PC.
goto end
:missing
echo ERROR: Safety Program PLUS.html, launcher.cs and SP_icon.ico must be in the same folder as this file.
goto end
:failed
echo FAILED: the exe was not created. Send a screenshot of this window to Claude.
:end
pause
