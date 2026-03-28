@echo off
chcp 65001 >nul
echo Building APK...

REM Set Android SDK path
set ANDROID_HOME=C:\Users\Administrator\AppData\Local\Android\Sdk
echo Android SDK: %ANDROID_HOME%

REM Check if android directory exists and has files
if exist android\app\src\main\AndroidManifest.xml (
    echo Android project exists.
) else (
    echo Android project not found. Need to generate it.
    echo Try: npx react-native init SixColorApp --directory .
    pause
    exit /b 1
)

REM Build APK
cd android
echo Building APK with Gradle...
call gradlew assembleRelease

if %errorlevel% equ 0 (
    echo APK built successfully!
    if exist app\build\outputs\apk\release\app-release.apk (
        echo APK: app\build\outputs\apk\release\app-release.apk
        dir app\build\outputs\apk\release\app-release.apk
    )
) else (
    echo Build failed.
)

cd ..