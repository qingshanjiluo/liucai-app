# 六彩APP APK构建脚本
# 此脚本尝试构建React Native Android APK

Write-Host "=== 六彩APP APK构建脚本 ===" -ForegroundColor Cyan
Write-Host "开始时间: $(Get-Date)" -ForegroundColor Yellow

# 检查必要工具
function Check-Tool {
    param([string]$ToolName, [string]$InstallGuide)
    
    $toolPath = Get-Command $ToolName -ErrorAction SilentlyContinue
    if ($toolPath) {
        Write-Host "✓ $ToolName 已安装: $($toolPath.Source)" -ForegroundColor Green
        return $true
    } else {
        Write-Host "✗ $ToolName 未安装" -ForegroundColor Red
        Write-Host "  安装指南: $InstallGuide" -ForegroundColor Yellow
        return $false
    }
}

# 检查工具
$allToolsAvailable = $true

Write-Host "`n检查构建工具..." -ForegroundColor Cyan
$allToolsAvailable = $allToolsAvailable -and (Check-Tool -ToolName "node" -InstallGuide "从 https://nodejs.org 安装Node.js")
$allToolsAvailable = $allToolsAvailable -and (Check-Tool -ToolName "npm" -InstallGuide "Node.js安装包包含npm")
$allToolsAvailable = $allToolsAvailable -and (Check-Tool -ToolName "java" -InstallGuide "从 https://adoptium.net 安装JDK 17+")
$allToolsAvailable = $allToolsAvailable -and (Check-Tool -ToolName "gradle" -InstallGuide "从 https://gradle.org 安装Gradle 或通过Android Studio安装")

# 检查Android SDK
$androidSDKPath = $env:ANDROID_HOME
if (-not $androidSDKPath) {
    $androidSDKPath = "${env:LOCALAPPDATA}\Android\Sdk"
}

if (Test-Path $androidSDKPath) {
    Write-Host "✓ Android SDK 目录: $androidSDKPath" -ForegroundColor Green
} else {
    Write-Host "✗ Android SDK 未找到" -ForegroundColor Red
    Write-Host "  请安装 Android Studio: https://developer.android.com/studio" -ForegroundColor Yellow
    $allToolsAvailable = $false
}

if (-not $allToolsAvailable) {
    Write-Host "`n❌ 缺少必要的构建工具，无法继续构建APK。" -ForegroundColor Red
    Write-Host "请先安装上述缺失的工具，然后重新运行此脚本。" -ForegroundColor Yellow
    Write-Host "`n快速安装指南:" -ForegroundColor Cyan
    Write-Host "1. 安装 Node.js: https://nodejs.org" -ForegroundColor White
    Write-Host "2. 安装 JDK 17: https://adoptium.net" -ForegroundColor White
    Write-Host "3. 安装 Android Studio: https://developer.android.com/studio" -ForegroundColor White
    Write-Host "4. 在Android Studio中安装Android SDK和构建工具" -ForegroundColor White
    Write-Host "5. 设置环境变量 ANDROID_HOME 指向SDK目录" -ForegroundColor White
    exit 1
}

Write-Host "`n✅ 所有必要工具已安装，开始构建..." -ForegroundColor Green

# 进入项目目录
Set-Location $PSScriptRoot

# 检查node_modules
if (-not (Test-Path "node_modules")) {
    Write-Host "安装npm依赖..." -ForegroundColor Yellow
    npm install --no-optional
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ npm依赖安装失败" -ForegroundColor Red
        exit 1
    }
}

# 检查android目录是否为空
$androidDir = "android"
if ((Test-Path $androidDir) -and (Get-ChildItem $androidDir -Force | Measure-Object).Count -eq 0) {
    Write-Host "android目录为空，需要生成Android项目..." -ForegroundColor Yellow
    Write-Host "请运行: npx react-native init SixColorApp --directory ." -ForegroundColor White
    Write-Host "注意: 这会覆盖现有文件，建议先备份" -ForegroundColor Yellow
    
    $response = Read-Host "是否继续? (y/n)"
    if ($response -ne 'y') {
        Write-Host "构建中止" -ForegroundColor Yellow
        exit 0
    }
    
    # 尝试生成Android项目
    npx react-native init SixColorApp --directory .
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ 生成Android项目失败" -ForegroundColor Red
        Write-Host "请手动运行: npx react-native init SixColorApp --directory ." -ForegroundColor Yellow
        exit 1
    }
}

# 构建APK
Write-Host "`n开始构建APK..." -ForegroundColor Cyan

# 方法1: 使用React Native CLI
Write-Host "尝试方法1: 使用React Native CLI构建..." -ForegroundColor Yellow
try {
    npx react-native run-android --variant=release --no-packager
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ APK构建成功!" -ForegroundColor Green
        $apkPath = "android\app\build\outputs\apk\release\app-release.apk"
        if (Test-Path $apkPath) {
            Write-Host "APK文件位置: $((Get-Item $apkPath).FullName)" -ForegroundColor Green
            Write-Host "文件大小: $((Get-Item $apkPath).Length / 1MB) MB" -ForegroundColor Green
        }
        exit 0
    }
} catch {
    Write-Host "方法1失败: $_" -ForegroundColor Red
}

# 方法2: 使用Gradle直接构建
Write-Host "`n尝试方法2: 使用Gradle直接构建..." -ForegroundColor Yellow
Set-Location android
try {
    .\gradlew assembleRelease --no-daemon
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ APK构建成功!" -ForegroundColor Green
        $apkPath = "app\build\outputs\apk\release\app-release.apk"
        if (Test-Path $apkPath) {
            Write-Host "APK文件位置: $((Get-Item $apkPath).FullName)" -ForegroundColor Green
            Write-Host "文件大小: $((Get-Item $apkPath).Length / 1MB) MB" -ForegroundColor Green
            
            # 复制到项目根目录方便访问
            Copy-Item $apkPath "..\sixcolor-app-release.apk" -Force
            Write-Host "已复制到: $((Get-Item "..\sixcolor-app-release.apk").FullName)" -ForegroundColor Green
        }
        exit 0
    } else {
        Write-Host "❌ Gradle构建失败" -ForegroundColor Red
    }
} catch {
    Write-Host "方法2失败: $_" -ForegroundColor Red
} finally {
    Set-Location ..
}

# 方法3: 使用云构建建议
Write-Host "`n❌ 本地构建失败，建议使用云构建服务:" -ForegroundColor Red
Write-Host "1. Microsoft App Center: https://appcenter.ms" -ForegroundColor Yellow
Write-Host "2. Expo Application Services: https://expo.dev" -ForegroundColor Yellow
Write-Host "3. GitHub Actions: 配置自动化构建流水线" -ForegroundColor Yellow

Write-Host "`n完成时间: $(Get-Date)" -ForegroundColor Yellow
exit 1