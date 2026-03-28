# APK验证脚本
Write-Host "=== APK验证脚本 ===" -ForegroundColor Cyan

$apkPath = ".\sixcolor-app-release.apk"
if (-not (Test-Path $apkPath)) {
    $apkPath = ".\android\app\build\outputs\apk\release\app-release.apk"
}

if (-not (Test-Path $apkPath)) {
    Write-Host "❌ 未找到APK文件" -ForegroundColor Red
    Write-Host "请先运行构建脚本生成APK" -ForegroundColor Yellow
    exit 1
}

Write-Host "✅ 找到APK文件: $((Get-Item $apkPath).FullName)" -ForegroundColor Green

# 显示APK信息
$fileInfo = Get-Item $apkPath
$fileSize = [math]::Round($fileInfo.Length / 1MB, 2)
Write-Host "文件大小: $fileSize MB" -ForegroundColor Yellow
Write-Host "修改时间: $($fileInfo.LastWriteTime)" -ForegroundColor Yellow

# 检查APK基本结构（如果aapt可用）
$aaptPath = "$env:ANDROID_HOME\build-tools\*\aapt.exe"
$aaptExe = Get-Item $aaptPath -ErrorAction SilentlyContinue | Select-Object -First 1

if ($aaptExe) {
    Write-Host "`n使用aapt检查APK信息..." -ForegroundColor Cyan
    try {
        & $aaptExe.FullName dump badging $apkPath | Select-String -Pattern "package:|application:|launchable-activity:|sdkVersion:" | ForEach-Object {
            Write-Host "  $_" -ForegroundColor White
        }
    } catch {
        Write-Host "  aapt检查失败: $_" -ForegroundColor Red
    }
} else {
    Write-Host "`n⚠ aapt工具未找到，跳过详细APK检查" -ForegroundColor Yellow
}

# 验证签名（如果apksigner可用）
$apksignerPath = "$env:ANDROID_HOME\build-tools\*\apksigner.bat"
$apksignerExe = Get-Item $apksignerPath -ErrorAction SilentlyContinue | Select-Object -First 1

if ($apksignerExe) {
    Write-Host "`n验证APK签名..." -ForegroundColor Cyan
    try {
        & $apksignerExe.FullName verify --verbose $apkPath 2>&1 | Select-String -Pattern "Verified|Signer" | ForEach-Object {
            Write-Host "  $_" -ForegroundColor White
        }
    } catch {
        Write-Host "  签名验证失败: $_" -ForegroundColor Red
    }
} else {
    Write-Host "`n⚠ apksigner工具未找到，跳过签名验证" -ForegroundColor Yellow
}

# 基本验证检查清单
Write-Host "`n=== APK验证检查清单 ===" -ForegroundColor Cyan

$checks = @(
    @{Name = "APK文件存在"; Condition = (Test-Path $apkPath)},
    @{Name = "文件大小合理 (>1MB)"; Condition = $fileSize -gt 1},
    @{Name = "文件扩展名为.apk"; Condition = $apkPath -match '\.apk$'}
)

foreach ($check in $checks) {
    if ($check.Condition) {
        Write-Host "  ✓ $($check.Name)" -ForegroundColor Green
    } else {
        Write-Host "  ✗ $($check.Name)" -ForegroundColor Red
    }
}

# 安装测试（如果adb可用）
$adbPath = "$env:ANDROID_HOME\platform-tools\adb.exe"
if (Test-Path $adbPath) {
    Write-Host "`n检测到adb，是否安装测试APK？" -ForegroundColor Cyan
    $response = Read-Host "输入'y'安装到设备，其他键跳过"
    if ($response -eq 'y') {
        Write-Host "安装APK到设备..." -ForegroundColor Yellow
        & $adbPath install -r $apkPath
    }
} else {
    Write-Host "`n⚠ adb未找到，跳过安装测试" -ForegroundColor Yellow
}

Write-Host "`n=== 验证完成 ===" -ForegroundColor Cyan
Write-Host "APK位置: $((Get-Item $apkPath).FullName)" -ForegroundColor Green
Write-Host "建议下一步:" -ForegroundColor Yellow
Write-Host "1. 在真实Android设备上测试APK" -ForegroundColor White
Write-Host "2. 检查所有功能是否正常工作" -ForegroundColor White
Write-Host "3. 使用Google Play Console进行预发布测试" -ForegroundColor White
Write-Host "4. 配置应用签名密钥用于正式发布" -ForegroundColor White