@echo off
rem Builds the single file screensaver and installs it as %SystemRoot%\System32\NotTheMatrix.scr

set SRC=%~dp0bin\publish\NotTheMatrix.exe
set DEST=%SystemRoot%\System32\NotTheMatrix.scr

dotnet publish "%~dp0NotTheMatrix.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o "%~dp0bin\publish" || exit /b 1

rem System32 needs admin, so only the copy asks for it
powershell -NoProfile -Command "Start-Process -Verb RunAs -Wait -FilePath cmd -ArgumentList '/c', 'copy /y \"%SRC%\" \"%DEST%\"'"

rem the elevated copy runs in its own window, so check the result here
fc /b "%SRC%" "%DEST%" >nul 2>&1
if errorlevel 1 (
    echo Install failed, %DEST% is missing or not the new build.
    exit /b 1
)
echo Installed %DEST%
