@echo off
chcp 65001 >nul
echo === 六彩APP APK构建脚本 ===
echo 开始时间: %date% %time%
echo.

REM 检查Node.js
where node >nul 2>nul
if %errorlevel% neq 0 (
    echo ❌ Node.js 未安装
    echo 请从 https://nodejs.org 安装Node.js
    exit /b 1
)
echo ✓ Node.js 已安装

REM 检查npm
where npm >nul 2>nul
if %errorlevel% neq 0 (
    echo ❌ npm 未安装
    exit /b 1
)
echo ✓ npm 已安装

REM 检查Java
where java >nul 2>nul
if %errorlevel% neq 0 (
    echo ❌ Java 未安装
    echo 请从 https://adoptium.net 安装JDK 17+
    exit /b 1
)
echo ✓ Java 已安装

REM 检查Android SDK
if "%ANDROID_HOME%"=="" (
    set ANDROID_HOME=%LOCALAPPDATA%\Android\Sdk
)

if not exist "%ANDROID_HOME%" (
    echo ❌ Android SDK 未找到
    echo 请安装 Android Studio: https://developer.android.com/studio
    echo 并设置 ANDROID_HOME 环境变量
    exit /b 1
)
echo ✓ Android SDK 目录: %ANDROID_HOME%

REM 检查gradle
where gradle >nul 2>nul
if %errorlevel% neq 0 (
    echo ⚠ Gradle 未在PATH中找到，将尝试使用gradlew
)

echo.
echo ✅ 所有必要工具已安装，开始构建...
echo.

REM 进入脚本所在目录
cd /d "%~dp0"

REM 检查node_modules
if not exist "node_modules" (
    echo 安装npm依赖...
    call npm install --no-optional
    if %errorlevel% neq 0 (
        echo ❌ npm依赖安装失败
        exit /b 1
    )
)

REM 检查android目录是否为空
if exist "android" (
    dir /b "android" >nul 2>nul
    if %errorlevel% equ 0 (
        echo android目录为空，需要生成Android项目...
        echo 请运行: npx react-native init SixColorApp --directory .
        echo 注意: 这会覆盖现有文件，建议先备份
        echo.
        set /p response=是否继续? (y/n): 
        if not "%response%"=="y" (
            echo 构建中止
            exit /b 0
        )
        
        echo 生成Android项目...
        call npx react-native init SixColorApp --directory .
        if %errorlevel% neq 0 (
            echo ❌ 生成Android项目失败
            echo 请手动运行: npx react-native init SixColorApp --directory .
            exit /b 1
        )
    )
)

echo.
echo 开始构建APK...
echo.

REM 方法1: 使用Gradle构建
if exist "android\gradlew" (
    echo 使用方法1: Gradle构建...
    cd android
    call gradlew assembleRelease --no-daemon
    if %errorlevel% equ 0 (
        echo ✅ APK构建成功!
        if exist "app\build\outputs\apk\release\app-release.apk" (
            for %%F in ("app\build\outputs\apk\release\app-release.apk") do (
                echo APK文件位置: %%~fF
                set size=%%~zF
                set /a sizeMB=size/1048576
                echo 文件大小: !sizeMB! MB
                
                REM 复制到项目根目录
                copy "app\build\outputs\apk\release\app-release.apk" "..\sixcolor-app-release.apk" >nul
                echo 已复制到: %%~dp0..\sixcolor-app-release.apk
            )
        )
        cd ..
        echo.
        echo 完成时间: %date% %time%
        exit /b 0
    )
    cd ..
)

REM 方法2: 使用React Native CLI
echo.
echo 尝试方法2: React Native CLI构建...
call npx react-native run-android --variant=release --no-packager
if %errorlevel% equ 0 (
    echo ✅ APK构建成功!
    if exist "android\app\build\outputs\apk\release\app-release.apk" (
        for %%F in ("android\app\build\outputs\apk\release\app-release.apk") do (
            echo APK文件位置: %%~fF
            set size=%%~zF
            set /a sizeMB=size/1048576
            echo 文件大小: !sizeMB! MB
        )
    )
    echo.
    echo 完成时间: %date% %time%
    exit /b 0
)

echo.
echo ❌ 构建失败
echo.
echo 建议:
echo 1. 确保Android Studio已安装并配置了Android SDK
echo 2. 确保ANDROID_HOME环境变量正确设置
echo 3. 尝试手动运行: cd android && gradlew assembleRelease
echo 4. 或使用云构建服务如 Microsoft App Center
echo.
echo 完成时间: %date% %time%
exit /b 1