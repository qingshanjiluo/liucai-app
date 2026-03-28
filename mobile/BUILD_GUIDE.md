# 六彩APP - Android APK 构建指南

本文档详细说明如何将React Native项目构建为Android APK安装包。

## 环境要求

### 1. 安装 Node.js 和 npm
- 下载并安装 [Node.js 18.x 或更高版本](https://nodejs.org/)
- 验证安装：
  ```bash
  node --version
  npm --version
  ```

### 2. 安装 Java Development Kit (JDK)
- 下载并安装 [JDK 17](https://www.oracle.com/java/technologies/downloads/#java17)
- 设置 JAVA_HOME 环境变量
- 验证安装：
  ```bash
  java --version
  ```

### 3. 安装 Android Studio 和 Android SDK
- 下载并安装 [Android Studio](https://developer.android.com/studio)
- 安装 Android SDK：
  - 打开 Android Studio
  - 进入 SDK Manager
  - 安装 Android SDK 33 或更高版本
  - 安装 Android SDK Build-Tools
  - 安装 Android SDK Platform-Tools
- 设置 ANDROID_HOME 环境变量：
  ```
  ANDROID_HOME=C:\Users\你的用户名\AppData\Local\Android\Sdk
  ```
- 将平台工具添加到 PATH：
  ```
  %ANDROID_HOME%\platform-tools
  %ANDROID_HOME%\tools
  %ANDROID_HOME%\tools\bin
  ```

### 4. 安装 React Native CLI
```bash
npm install -g react-native-cli
```

## 项目设置

### 1. 安装项目依赖
```bash
cd mobile
npm install
```

### 2. 链接原生依赖（如果需要）
```bash
npx react-native link
```

### 3. 配置Android项目
确保 `android` 目录包含完整的React Native Android项目结构。如果 `android` 目录为空，需要生成Android项目：

```bash
npx react-native init SixColorApp --directory .
# 注意：这会覆盖现有文件，请先备份
```

或者手动创建Android项目结构。

## 构建APK

### 方法一：使用React Native CLI构建（开发版）
```bash
cd mobile
npx react-native run-android --variant=release
```

### 方法二：使用Gradle直接构建
```bash
cd mobile/android
./gradlew assembleRelease
```

构建完成后，APK文件位于：
```
mobile/android/app/build/outputs/apk/release/app-release.apk
```

### 方法三：生成AAB包（用于Google Play发布）
```bash
cd mobile/android
./gradlew bundleRelease
```

AAB文件位于：
```
mobile/android/app/build/outputs/bundle/release/app-release.aab
```

## 配置签名密钥

### 1. 生成签名密钥
```bash
keytool -genkeypair -v -keystore sixcolor-release.keystore -alias sixcolor-key -keyalg RSA -keysize 2048 -validity 10000
```

### 2. 配置Gradle使用签名密钥
在 `mobile/android/gradle.properties` 中添加：
```
MYAPP_RELEASE_STORE_FILE=sixcolor-release.keystore
MYAPP_RELEASE_KEY_ALIAS=sixcolor-key
MYAPP_RELEASE_STORE_PASSWORD=你的密码
MYAPP_RELEASE_KEY_PASSWORD=你的密码
```

在 `mobile/android/app/build.gradle` 中配置签名：
```gradle
android {
    ...
    signingConfigs {
        release {
            if (project.hasProperty('MYAPP_RELEASE_STORE_FILE')) {
                storeFile file(MYAPP_RELEASE_STORE_FILE)
                storePassword MYAPP_RELEASE_STORE_PASSWORD
                keyAlias MYAPP_RELEASE_KEY_ALIAS
                keyPassword MYAPP_RELEASE_KEY_PASSWORD
            }
        }
    }
    buildTypes {
        release {
            ...
            signingConfig signingConfigs.release
        }
    }
}
```

## 优化APK大小

### 1. 启用ProGuard代码混淆
在 `mobile/android/app/build.gradle` 中：
```gradle
android {
    buildTypes {
        release {
            minifyEnabled true
            proguardFiles getDefaultProguardFile("proguard-android.txt"), "proguard-rules.pro"
        }
    }
}
```

### 2. 启用资源缩减
```gradle
android {
    buildTypes {
        release {
            shrinkResources true
        }
    }
}
```

## 常见问题解决

### 1. 构建失败：找不到SDK
- 检查 ANDROID_HOME 环境变量是否正确设置
- 确保已安装所需的Android SDK版本

### 2. 构建失败：Java版本不兼容
- 确保使用JDK 17或11
- 检查JAVA_HOME环境变量

### 3. 构建失败：内存不足
- 增加Gradle堆大小，在 `gradle.properties` 中添加：
  ```
  org.gradle.jvmargs=-Xmx4096m -XX:MaxMetaspaceSize=1024m
  ```

### 4. 应用启动崩溃：原生模块未链接
- 运行 `npx react-native link` 链接所有原生模块
- 对于自动链接的库，可能需要手动配置

## 测试APK

### 1. 安装到设备
```bash
adb install mobile/android/app/build/outputs/apk/release/app-release.apk
```

### 2. 检查日志
```bash
adb logcat | findstr "ReactNative"
```

## 云构建选项

如果本地环境配置困难，可以考虑使用云构建服务：

1. **Microsoft App Center** - https://appcenter.ms
2. **Expo Application Services** - https://expo.dev
3. **Bitrise** - https://www.bitrise.io
4. **GitHub Actions** - 自动化构建流水线

## 下一步

1. 配置持续集成/持续部署 (CI/CD) 流水线
2. 设置自动化测试
3. 配置应用分发渠道（Google Play、应用商店等）
4. 添加应用分析和崩溃监控

## 获取帮助

- React Native官方文档：https://reactnative.dev/docs/getting-started
- Android开发文档：https://developer.android.com/docs
- 项目问题跟踪：查看项目文档