#!/bin/bash

echo "=== 六彩APP项目验证脚本 ==="
echo "开始时间: $(date)"
echo ""

# 检查目录结构
echo "1. 检查项目目录结构..."
required_dirs=(
  "mobile"
  "backend"
  "shared"
  "infrastructure"
  "docs"
  "plans"
)

for dir in "${required_dirs[@]}"; do
  if [ -d "$dir" ]; then
    echo "  ✓ 目录存在: $dir"
  else
    echo "  ✗ 目录缺失: $dir"
    exit 1
  fi
done

# 检查后端关键文件
echo ""
echo "2. 检查后端关键文件..."
backend_files=(
  "backend/package.json"
  "backend/tsconfig.json"
  "backend/nest-cli.json"
  "backend/.env.example"
  "backend/src/main.ts"
  "backend/src/app.module.ts"
  "backend/src/app.controller.ts"
  "backend/src/app.service.ts"
  "backend/docker-compose.yml"
  "backend/Dockerfile"
)

for file in "${backend_files[@]}"; do
  if [ -f "$file" ]; then
    echo "  ✓ 文件存在: $file"
  else
    echo "  ✗ 文件缺失: $file"
    exit 1
  fi
done

# 检查数据库初始化脚本
echo ""
echo "3. 检查数据库配置..."
if [ -f "infrastructure/docker/database/postgres/init.sql" ]; then
  echo "  ✓ 数据库初始化脚本存在"
else
  echo "  ✗ 数据库初始化脚本缺失"
  exit 1
fi

# 检查部署文档
echo ""
echo "4. 检查部署文档..."
docs_files=(
  "docs/development/setup-guide.md"
  "docs/architecture/deployment-guide.md"
)

for file in "${docs_files[@]}"; do
  if [ -f "$file" ]; then
    echo "  ✓ 文档存在: $file"
  else
    echo "  ✗ 文档缺失: $file"
    exit 1
  fi
done

# 检查项目设计文档
echo ""
echo "5. 检查项目设计文档..."
plan_files=(
  "plans/项目架构设计.md"
  "plans/项目目录结构.md"
  "plans/数据库设计.md"
  "plans/API接口规范.md"
)

for file in "${plan_files[@]}"; do
  if [ -f "$file" ]; then
    echo "  ✓ 设计文档存在: $file"
  else
    echo "  ✗ 设计文档缺失: $file"
    exit 1
  fi
done

# 验证TypeScript配置
echo ""
echo "6. 验证TypeScript配置..."
if command -v node &> /dev/null; then
  cd backend
  if npx tsc --noEmit --project tsconfig.json 2>/dev/null; then
    echo "  ✓ TypeScript配置有效"
  else
    echo "  ✗ TypeScript配置有错误"
    exit 1
  fi
  cd ..
else
  echo "  ⚠  Node.js未安装，跳过TypeScript验证"
fi

# 验证Docker配置
echo ""
echo "7. 验证Docker配置..."
if command -v docker &> /dev/null; then
  if docker-compose --version &> /dev/null; then
    echo "  ✓ Docker和Docker Compose已安装"
    
    # 检查docker-compose.yml语法
    cd backend
    if docker-compose config -q; then
      echo "  ✓ docker-compose.yml语法正确"
    else
      echo "  ✗ docker-compose.yml语法错误"
      exit 1
    fi
    cd ..
  else
    echo "  ⚠  Docker Compose未安装"
  fi
else
  echo "  ⚠  Docker未安装"
fi

echo ""
echo "=== 验证完成 ==="
echo "所有关键文件和目录检查通过！"
echo "项目结构完整，可以开始开发。"
echo ""
echo "下一步建议:"
echo "1. 进入backend目录: cd backend"
echo "2. 安装依赖: npm install"
echo "3. 启动开发环境: npm run docker:up"
echo "4. 访问API文档: http://localhost:3000/api/docs"
echo ""
echo "结束时间: $(date)"