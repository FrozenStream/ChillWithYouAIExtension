@echo off
set TARGET_FOLDER=../BepInEx/plugins/test/

if not exist "%TARGET_FOLDER%" mkdir "%TARGET_FOLDER%"

dotnet build

if exist "bin/Debug/netstandard2.1/AIExtension.dll" (
    echo Copying AIExtension.dll to %TARGET_FOLDER%
    cp "bin/Debug/netstandard2.1/AIExtension.dll" "%TARGET_FOLDER%"
) else (
    echo Error: Could not find the compiled DLL file.
)

