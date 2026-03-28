# 六彩APP - 生产环境部署指南

## 部署架构

### 1. 系统架构图
```
┌─────────────────────────────────────────────────────────┐
│                   负载均衡器 (Nginx/ALB)                  │
└──────────────────────────┬──────────────────────────────┘
                           │
        ┌──────────────────┼──────────────────┐
        │                  │                  │
┌───────▼──────┐  ┌───────▼──────┐  ┌───────▼──────┐
│  后端服务实例  │  │  后端服务实例  │  │  后端服务实例  │
│   (容器)     │  │   (容器)     │  │   (容器)     │
└───────┬──────┘  └───────┬──────┘  └───────┬──────┘
        │                  │                  │
┌───────▼─────────────────▼──────────────────▼──────┐
│               服务发现 (Consul)                    │
└─────────────────────────┬─────────────────────────┘
                           │
        ┌──────────────────┼──────────────────┐
        │                  │                  │
┌───────▼──────┐  ┌───────▼──────┐  ┌───────▼──────┐
│  PostgreSQL  │  │    Redis     │  │  对象存储     │
│   (主从)     │  │   (集群)     │  │  (OSS/S3)    │
└──────────────┘  └──────────────┘  └──────────────┘
```

### 2. 基础设施要求
- **服务器**: 至少 3 台 4核8GB 云服务器
- **数据库**: PostgreSQL 14+ 主从复制
- **缓存**: Redis 7+ 集群模式
- **存储**: 对象存储 (阿里云OSS/AWS S3)
- **网络**: 负载均衡器，CDN，防火墙
- **监控**: Prometheus + Grafana + ELK Stack

## 部署步骤

### 阶段1: 基础设施准备

#### 1.1 云服务配置
```bash
# 创建安全组规则
- 开放端口: 80, 443, 3000, 5432, 6379, 9090, 3001
- 限制访问: 仅允许特定IP访问管理端口

# 创建VPC和子网
# 配置负载均衡器
# 申请SSL证书
```

#### 1.2 数据库部署
```bash
# 主数据库
docker run -d \
  --name postgres-master \
  -e POSTGRES_USER=sixcolor \
  -e POSTGRES_PASSWORD=<secure_password> \
  -e POSTGRES_DB=sixcolor \
  -v postgres-data:/var/lib/postgresql/data \
  -p 5432:5432 \
  postgres:14-alpine

# 从数据库
docker run -d \
  --name postgres-replica \
  -e POSTGRES_USER=sixcolor \
  -e POSTGRES_PASSWORD=<secure_password> \
  -e POSTGRES_DB=sixcolor \
  -v postgres-replica-data:/var/lib/postgresql/data \
  -p 5433:5432 \
  postgres:14-alpine \
  -c "primary_conninfo=host=<master_ip> port=5432 user=replication password=<replication_password>"
```

#### 1.3 Redis集群部署
```bash
# 创建Redis集群 (6个节点，3主3从)
docker run -d --name redis-node1 -p 6379:6379 redis:7-alpine redis-server --cluster-enabled yes
docker run -d --name redis-node2 -p 6380:6379 redis:7-alpine redis-server --cluster-enabled yes
docker run -d --name redis-node3 -p 6381:6379 redis:7-alpine redis-server --cluster-enabled yes
docker run -d --name redis-node4 -p 6382:6379 redis:7-alpine redis-server --cluster-enabled yes
docker run -d --name redis-node5 -p 6383:6379 redis:7-alpine redis-server --cluster-enabled yes
docker run -d --name redis-node6 -p 6384:6379 redis:7-alpine redis-server --cluster-enabled yes

# 创建集群
redis-cli --cluster create \
  <node1_ip>:6379 <node2_ip>:6379 <node3_ip>:6379 \
  <node4_ip>:6379 <node5_ip>:6379 <node6_ip>:6379 \
  --cluster-replicas 1
```

### 阶段2: 应用部署

#### 2.1 构建Docker镜像
```bash
# 构建后端镜像
cd backend
docker build -t sixcolor-backend:${VERSION} .

# 推送到镜像仓库
docker tag sixcolor-backend:${VERSION} registry.example.com/sixcolor/backend:${VERSION}
docker push registry.example.com/sixcolor/backend:${VERSION}
```

#### 2.2 Kubernetes部署 (推荐)
```yaml
# deployment.yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: sixcolor-backend
  namespace: sixcolor
spec:
  replicas: 3
  selector:
    matchLabels:
      app: sixcolor-backend
  template:
    metadata:
      labels:
        app: sixcolor-backend
    spec:
      containers:
      - name: backend
        image: registry.example.com/sixcolor/backend:${VERSION}
        ports:
        - containerPort: 3000
        env:
        - name: NODE_ENV
          value: "production"
        - name: DATABASE_HOST
          valueFrom:
            secretKeyRef:
              name: database-secret
              key: host
        # ... 其他环境变量
        resources:
          requests:
            memory: "512Mi"
            cpu: "250m"
          limits:
            memory: "1Gi"
            cpu: "500m"
        livenessProbe:
          httpGet:
            path: /health
            port: 3000
          initialDelaySeconds: 30
          periodSeconds: 10
        readinessProbe:
          httpGet:
            path: /health
            port: 3000
          initialDelaySeconds: 5
          periodSeconds: 5
```

#### 2.3 Docker Compose部署 (简化版)
```bash
# 生产环境 docker-compose.prod.yml
version: '3.8'
services:
  backend:
    image: registry.example.com/sixcolor/backend:${VERSION}
    deploy:
      replicas: 3
      restart_policy:
        condition: on-failure
    environment:
      NODE_ENV: production
      DATABASE_HOST: ${DATABASE_HOST}
      DATABASE_PASSWORD: ${DATABASE_PASSWORD}
      REDIS_HOST: ${REDIS_HOST}
    ports:
      - "3000:3000"
    networks:
      - sixcolor-network

# 启动服务
docker stack deploy -c docker-compose.prod.yml sixcolor
```

### 阶段3: 配置管理

#### 3.1 环境变量配置
```bash
# .env.production
NODE_ENV=production
APP_NAME=六彩APP生产环境
PORT=3000
API_PREFIX=/api/v1

# 数据库配置
DATABASE_HOST=postgres-master.example.com
DATABASE_PORT=5432
DATABASE_USERNAME=sixcolor
DATABASE_PASSWORD=<secure_password>
DATABASE_NAME=sixcolor
DATABASE_SYNCHRONIZE=false

# Redis配置
REDIS_HOST=redis-cluster.example.com
REDIS_PORT=6379
REDIS_PASSWORD=<secure_password>

# JWT配置
JWT_SECRET=<secure_random_string>
JWT_ACCESS_TOKEN_EXPIRES_IN=7d
JWT_REFRESH_TOKEN_EXPIRES_IN=30d

# 第三方服务配置
ALIYUN_SMS_ACCESS_KEY_ID=<your_key>
ALIYUN_SMS_ACCESS_KEY_SECRET=<your_secret>
OSS_ACCESS_KEY_ID=<your_key>
OSS_ACCESS_KEY_SECRET=<your_secret>
```

#### 3.2 配置文件管理
```bash
# 使用配置管理工具
# 1. Kubernetes ConfigMap
kubectl create configmap backend-config \
  --from-file=.env.production

# 2. HashiCorp Vault
vault write secret/sixcolor/production \
  database_password=<password> \
  jwt_secret=<secret>
```

### 阶段4: 数据迁移

#### 4.1 数据库迁移
```bash
# 运行迁移
npm run migration:run

# 验证迁移状态
npm run typeorm -- migration:show
```

#### 4.2 数据备份
```bash
# 数据库备份脚本
#!/bin/bash
BACKUP_DIR="/backup/postgres"
DATE=$(date +%Y%m%d_%H%M%S)

# 备份数据库
pg_dump -h ${DATABASE_HOST} -U ${DATABASE_USERNAME} ${DATABASE_NAME} > \
  ${BACKUP_DIR}/backup_${DATE}.sql

# 压缩备份
gzip ${BACKUP_DIR}/backup_${DATE}.sql

# 保留最近7天备份
find ${BACKUP_DIR} -name "*.sql.gz" -mtime +7 -delete
```

### 阶段5: 监控和日志

#### 5.1 监控配置
```bash
# Prometheus 配置
global:
  scrape_interval: 15s

scrape_configs:
  - job_name: 'sixcolor-backend'
    static_configs:
      - targets: ['backend1:3000', 'backend2:3000', 'backend3:3000']
    metrics_path: '/metrics'

# Grafana 仪表板
# 导入预配置的仪表板模板
```

#### 5.2 日志收集
```bash
# ELK Stack 配置
# Filebeat 配置
filebeat.inputs:
- type: log
  paths:
    - /var/log/sixcolor/*.log

output.elasticsearch:
  hosts: ["elasticsearch:9200"]
```

## 运维操作

### 1. 日常维护
```bash
# 查看服务状态
docker ps
kubectl get pods -n sixcolor

# 查看日志
docker logs sixcolor-backend
kubectl logs -f deployment/sixcolor-backend -n sixcolor

# 监控指标
curl http://localhost:3000/metrics
```

### 2. 版本更新
```bash
# 滚动更新
kubectl set image deployment/sixcolor-backend \
  backend=registry.example.com/sixcolor/backend:${NEW_VERSION} \
  -n sixcolor

# 回滚
kubectl rollout undo deployment/sixcolor-backend -n sixcolor
```

### 3. 故障排查
```bash
# 检查服务健康
curl -f http://localhost:3000/health

# 检查数据库连接
pg_isready -h ${DATABASE_HOST} -p ${DATABASE_PORT}

# 检查Redis连接
redis-cli -h ${REDIS_HOST} -p ${REDIS_PORT} ping

# 查看错误日志
journalctl -u sixcolor-backend -f
```

### 4. 性能优化
```bash
# 数据库优化
# 1. 创建索引
# 2. 查询优化
# 3. 连接池配置

# 应用优化
# 1. 启用缓存
# 2. 启用压缩
# 3. 启用CDN
```

## 安全配置

### 1. 网络安全
- 配置防火墙规则
- 启用DDoS防护
- 配置WAF
- 启用SSL/TLS

### 2. 数据安全
- 数据库加密
- 传输层加密
- 敏感信息加密存储
- 定期安全审计

### 3. 访问控制
- 最小权限原则
- API访问限制
- 身份验证和授权
- 审计日志

## 备份和恢复

### 1. 备份策略
```bash
# 每日全量备份
# 每小时增量备份
# 异地备份存储
```

### 2. 恢复流程
```bash
# 数据库恢复
pg_restore -h ${DATABASE_HOST} -U ${DATABASE_USERNAME} \
  -d ${DATABASE_NAME} backup_file.sql

# 应用恢复
# 1. 回滚到上一个版本
# 2. 恢复配置文件
# 3. 重启服务
```

## 扩展性考虑

### 1. 水平扩展
- 增加后端实例数量
- 数据库读写分离
- Redis集群扩展
- 负载均衡器扩展

### 2. 垂直扩展
- 升级服务器配置
- 优化数据库性能
- 优化应用性能

## 成本优化

### 1. 资源优化
- 自动扩缩容
- 使用预留实例
- 优化存储类型
- 清理无用资源

### 2. 监控成本
- 设置预算告警
- 分析成本报告
- 优化资源使用

## 支持联系方式

- **运维团队**: ops@sixcolor.app
- **紧急联系人**: +86 138 0000 0000
- **监控告警**: 钉钉/企业微信机器人
- **文档地址**: https://docs.sixcolor.app

---

**最后更新**: 2026-03-27  
**版本**: 1.0.0  
**作者**: 六彩APP技术团队