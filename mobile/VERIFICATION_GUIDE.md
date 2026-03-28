# APK 验证指南

构建APK后，请按照以下步骤验证APK文件：

## 1. 基本验证

### 检查APK文件信息
```bash
# 使用aapt工具检查APK信息
aapt dump badging app-release.apk

# 检查APK大小
dir app-release.apk
```

### 验证签名
```bash
# 检查APK签名
apksigner verify --verbose app-release.apk

# 或使用jarsigner
jarsigner -verify -verbose -certs app-release.apk
```

## 2. 安装测试

### 安装到Android设备
```bash
# 连接Android设备或启动模拟器
adb devices

# 安装APK
adb install app-release.apk

# 如果已安装，先卸载
adb uninstall com.sixcolorapp
```

### 启动应用
```bash
# 启动应用
adb shell am start -n com.sixcolorapp/.MainActivity

# 查看应用日志
adb logcat | findstr "SixColorApp"
```

## 3. 功能测试

### 基本功能检查
1. **应用启动** - 应用是否能正常启动
2. **界面显示** - 所有界面元素是否正确显示
3. **导航功能** - 底部导航栏是否能正常切换
4. **响应性能** - 应用响应是否流畅

### 核心功能测试
根据PRD文档，验证以下核心功能：
- 注册/登录界面
- 匹配功能界面
- 聊天功能界面
- 个人中心界面

## 4. 性能测试

### 内存使用
```bash
# 查看应用内存使用
adb shell dumpsys meminfo com.sixcolorapp
```

### CPU使用
```bash
# 查看应用CPU使用
adb shell top -n 1 | findstr com.sixcolorapp
```

### 启动时间
```bash
# 测量应用启动时间
adb shell am start -W -n com.sixcolorapp/.MainActivity
```

## 5. 兼容性测试

### 测试不同Android版本
- Android 11 (API 30)
- Android 12 (API 31)
- Android 13 (API 33)
- Android 14 (API 34)

### 测试不同屏幕尺寸
- 手机 (1080x1920)
- 平板 (2560x1600)

## 6. 安全测试

### 检查敏感信息
- 确保没有硬编码的密钥
- 检查网络请求是否使用HTTPS
- 验证数据存储是否加密

### 权限检查
```bash
# 查看应用请求的权限
aapt dump permissions app-release.apk
```

## 7. 发布前检查清单

### 必须完成的项目
- [ ] APK已正确签名
- [ ] 应用名称和图标正确
- [ ] 版本号设置正确
- [ ] 包名符合规范 (com.sixcolorapp)
- [ ] 所有功能正常工作
- [ ] 无崩溃或ANR问题
- [ ] 隐私政策链接正确
- [ ] 应用描述完整

### 优化项目
- [ ] APK大小优化（建议 < 50MB）
- [ ] 启动时间优化（< 2秒）
- [ ] 内存使用优化
- [ ] 电池消耗优化

## 8. 问题排查

### 常见问题及解决方案

#### 问题：应用启动后立即崩溃
**可能原因：**
- 缺少原生依赖
- 权限未正确配置
- 资源文件缺失

**解决方案：**
1. 检查日志：
   ```bash
   adb logcat | findstr "AndroidRuntime"
   ```
2. 确保所有原生模块已正确链接
3. 检查AndroidManifest.xml中的权限配置

#### 问题：界面显示异常
**可能原因：**
- 样式资源缺失
- 字体文件未包含
- 图片资源问题

**解决方案：**
1. 检查资源文件是否包含在APK中：
   ```bash
   aapt list app-release.apk
   ```
2. 验证图片格式和尺寸
3. 检查样式定义

#### 问题：网络请求失败
**可能原因：**
- 网络权限未配置
- HTTPS证书问题
- 后端API地址错误

**解决方案：**
1. 检查AndroidManifest.xml中的网络权限
2. 验证API端点配置
3. 测试网络连接

## 9. 发布准备

### Google Play要求
- [ ] 准备应用截图（至少2张）
- [ ] 编写应用描述
- [ ] 设置应用分类
- [ ] 配置内容分级
- [ ] 准备隐私政策
- [ ] 设置定价和分发范围

### 国内应用商店要求
- [ ] 软件著作权证书
- [ ] ICP备案号
- [ ] 实名认证
- [ ] 符合内容审核要求

## 10. 监控和分析

### 集成分析工具
考虑集成以下工具：
- **Firebase Analytics** - 用户行为分析
- **Sentry** - 错误监控
- **App Center** - 崩溃报告
- **Google Play Console** - 应用性能监控

### 关键指标监控
- 日活跃用户 (DAU)
- 用户留存率
- 崩溃率
- 应用评分

## 获取帮助

如果遇到问题，请参考：
1. React Native官方文档
2. Android开发者文档
3. 项目文档中的开发指南
4. 在线社区（Stack Overflow, GitHub Issues）