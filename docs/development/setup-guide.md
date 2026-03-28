# 六彩APP - 开发环境搭建指南

## 系统要求

- **操作系统**: Windows 10/11, macOS 10.15+, Ubuntu 20.04+
- **Node.js**: 18.x 或更高版本
- **Docker**: 20.10+ 和 Docker Compose 2.0+
- **数据库**: PostgreSQL 14+, Redis 7+
- **内存**: 至少 8GB RAM
- **磁盘空间**: 至少 10GB 可用空间

## 环境准备

### 1. 安装 Node.js 和 npm

#### Windows/macOS
- 下载并安装 [Node.js 18.x](https://nodejs.org/)
- 验证安装:
  ```bash
  node --version
  npm --version
  ```

#### Linux (Ubuntu/Debian)
```bash
curl -fsSL https://deb.nodesource.com/setup_18.x | sudo -E bash -
sudo apt-get install -y nodejs
```

### 2. 安装 Docker 和 Docker Compose

#### Windows/macOS
- 下载并安装 [Docker Desktop](https://www.docker.com/products/docker-desktop)

#### Linux (Ubuntu/Debian)
```bash
# 安装 Docker
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh

# 安装 Docker Compose
sudo curl -L "https://github.com/docker/compose/releases/latest/download/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose
sudo chmod +x /usr/local/bin/docker-compose

# 验证安装
docker --version
docker-compose --version
```

### 3. 安装 Git
```bash
# Windows: 下载并安装 Git for Windows
# macOS: brew install git
# Linux: sudo apt-get install git
```

## 项目初始化

### 1. 克隆代码仓库
```bash
git clone <repository-url>
cd six-color-app
```

### 2. 后端项目设置

#### 安装依赖
```bash
cd backend
npm install
```

#### 配置环境变量
```bash
# 复制环境变量模板
cp .env.example .env.development

# 编辑环境变量配置
# 根据你的环境修改 .env.development 文件
```

#### 启动开发环境
```bash
# 使用 Docker Compose 启动所有服务
npm run docker:up

# 或者手动启动后端服务
npm run start:dev
```

### 3. 数据库迁移
```bash
# 运行数据库迁移
npm run migration:run

# 运行种子数据
npm run seed:run
```

## 开发环境访问

### 服务地址
- **后端API**: http://localhost:3000
- **API文档**: http://localhost:3000/api/docs
- **健康检查**: http://localhost:3000/health
- **PostgreSQL**: localhost:5432
- **Redis**: localhost:6379
- **Prometheus**: http://localhost:9090
- **Grafana**: http://localhost:3001 (admin/admin)

### 测试账号
```
手机号: +8613812345678
验证码: 123456
密码: Password123
```

## 开发工作流

### 1. 代码规范
- 使用 ESLint 和 Prettier 进行代码格式化
- 提交前运行代码检查:
  ```bash
  npm run lint
  npm run format
  ```

### 2. 测试
```bash
# 运行单元测试
npm run test

# 运行集成测试
npm run test:e2e

# 运行测试覆盖率
npm run test:cov
```

### 3. 数据库操作
```bash
# 生成迁移文件
npm run migration:generate -- MigrationName

# 运行迁移
npm run migration:run

# 回滚迁移
npm run migration:revert
```

### 4. 构建与部署
```bash
# 构建生产版本
npm run build

# 启动生产版本
npm run start:prod

# Docker 构建
docker build -t sixcolor-backend:latest .
```

## 常见问题排查

### 1. 端口冲突
如果端口被占用，修改 `.env.development` 中的端口配置:
```
PORT=3001
DATABASE_PORT=5433
REDIS_PORT=6380
```

### 2. 数据库连接失败
检查 Docker 容器状态:
```bash
docker ps
docker logs sixcolor-postgres
```

### 3. 依赖安装失败
清理缓存并重新安装:
```bash
rm -rf node_modules package-lock.json
npm cache clean --force
npm install
```

### 4. 内存不足
增加 Docker 资源限制:
- Docker Desktop: Settings → Resources → Memory (至少 4GB)
- 或者减少服务数量

## 开发工具推荐

### 1. IDE 配置
- **VS Code**: 安装以下扩展:
  - ESLint
  - Prettier
  - Docker
  - PostgreSQL
  - REST Client

### 2. 数据库管理工具
- **pgAdmin**: PostgreSQL 管理
- **RedisInsight**: Redis 管理
- **TablePlus**: 多数据库管理

### 3. API 测试工具
- **Postman**: API 测试和文档
- **Insomnia**: 开源 API 测试工具
- **Swagger UI**: 内置 API 文档

## 下一步

1. 配置前端移动端开发环境
2. 配置 CI/CD 流水线
3. 配置生产环境部署
4. 配置监控和告警

## 获取帮助

- 查看项目文档: `docs/` 目录
- 查看 API 文档: http://localhost:3000/api/docs
- 提交 Issue: 项目 Issue 跟踪系统
- 联系开发团队: 内部沟通渠道