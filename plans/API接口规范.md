# 六彩APP - API接口规范

## API基础规范

### 1. 通用约定
- **协议**: HTTPS
- **域名**: `api.sixcolor.app` (生产), `api-dev.sixcolor.app` (开发)
- **版本**: `v1` 路径前缀 `/api/v1`
- **数据格式**: JSON
- **字符编码**: UTF-8
- **时区**: UTC+8 (北京时间)

### 2. 请求头
```http
Authorization: Bearer {access_token}
Content-Type: application/json
Accept: application/json
X-Request-ID: {uuid}  # 请求追踪ID
X-Device-ID: {device_id}  # 设备ID
X-Platform: ios/android/web  # 平台
X-App-Version: 1.0.0  # 应用版本
```

### 3. 响应格式
```json
{
  "code": 200,
  "message": "成功",
  "data": {},  // 成功时返回数据
  "error": null,  // 错误时返回错误信息
  "timestamp": "2026-03-27T15:30:20.541Z",
  "request_id": "uuid"
}
```

### 4. 状态码
| 状态码 | 说明 |
|--------|------|
| 200 | 成功 |
| 201 | 创建成功 |
| 400 | 请求参数错误 |
| 401 | 未授权 |
| 403 | 禁止访问 |
| 404 | 资源不存在 |
| 409 | 资源冲突 |
| 422 | 验证失败 |
| 429 | 请求过于频繁 |
| 500 | 服务器内部错误 |

### 5. 分页参数
```json
{
  "page": 1,
  "page_size": 20,
  "total": 100,
  "total_pages": 5,
  "data": []
}
```

## 认证模块 API

### 1. 发送短信验证码
```http
POST /api/v1/auth/sms/send
```

**请求参数:**
```json
{
  "phone": "+8613812345678",
  "type": "register"  // register/login/reset_password
}
```

**响应:**
```json
{
  "code": 200,
  "message": "验证码已发送",
  "data": {
    "expires_in": 300  // 有效期（秒）
  }
}
```

### 2. 手机号注册
```http
POST /api/v1/auth/register/phone
```

**请求参数:**
```json
{
  "phone": "+8613812345678",
  "code": "123456",
  "password": "Password123"
}
```

**响应:**
```json
{
  "code": 201,
  "message": "注册成功",
  "data": {
    "user": { /* 用户信息 */ },
    "tokens": {
      "access_token": "jwt_token",
      "refresh_token": "refresh_token",
      "expires_in": 604800
    },
    "requires_profile_completion": true
  }
}
```

### 3. 手机号登录
```http
POST /api/v1/auth/login/phone
```

**请求参数:**
```json
{
  "phone": "+8613812345678",
  "password": "Password123"
}
```

**响应:** 同注册响应

### 4. 第三方登录
```http
POST /api/v1/auth/login/{provider}
```

**路径参数:**
- `provider`: wechat/qq/apple

**请求参数:**
```json
{
  "code": "authorization_code",
  "redirect_uri": "https://..."
}
```

**响应:** 同注册响应

### 5. 刷新令牌
```http
POST /api/v1/auth/refresh
```

**请求头:**
```http
Authorization: Bearer {refresh_token}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "access_token": "new_jwt_token",
    "refresh_token": "new_refresh_token",
    "expires_in": 604800
  }
}
```

### 6. 退出登录
```http
POST /api/v1/auth/logout
```

**响应:**
```json
{
  "code": 200,
  "message": "退出成功"
}
```

## 用户模块 API

### 1. 获取当前用户信息
```http
GET /api/v1/users/me
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "id": "uuid",
    "phone": "+8613812345678",
    "username": "张三",
    "avatar_url": "https://...",
    "gender": "male",
    "age": 25,
    "bio": "个人简介",
    "location": {
      "latitude": 39.9042,
      "longitude": 116.4074
    },
    "city": "北京市",
    "district": "朝阳区",
    "orientation": "heterosexual",
    "relationship_status": "single",
    "tags": ["电影", "美食", "旅行"],
    "photos": [
      { "url": "https://...", "order": 0, "is_avatar": true }
    ],
    "settings": { /* 用户设置 */ },
    "is_verified": true,
    "created_at": "2026-03-27T07:30:20.541Z"
  }
}
```

### 2. 更新用户资料
```http
PUT /api/v1/users/me
```

**请求参数:**
```json
{
  "username": "新昵称",
  "gender": "female",
  "birth_date": "2000-01-01",
  "bio": "新的个人简介",
  "orientation": "bisexual",
  "relationship_status": "in_relationship",
  "tags": ["新标签1", "新标签2"]
}
```

**响应:** 返回更新后的用户信息

### 3. 上传用户头像
```http
POST /api/v1/users/me/avatar
Content-Type: multipart/form-data
```

**表单字段:**
- `avatar`: 图片文件

**响应:**
```json
{
  "code": 200,
  "data": {
    "avatar_url": "https://oss.sixcolor.app/avatars/uuid.jpg"
  }
}
```

### 4. 上传用户相册
```http
POST /api/v1/users/me/photos
Content-Type: multipart/form-data
```

**表单字段:**
- `photos[]`: 多个图片文件

**响应:**
```json
{
  "code": 200,
  "data": {
    "photos": [
      { "id": "uuid", "url": "https://...", "order": 0 }
    ]
  }
}
```

### 5. 更新用户设置
```http
PUT /api/v1/users/me/settings
```

**请求参数:**
```json
{
  "show_age": true,
  "show_location": false,
  "allow_stranger_messages": true,
  "allow_super_likes": true,
  "match_distance": 5000,
  "notification_enabled": true,
  "privacy_level": "friends_only"
}
```

**响应:** 返回更新后的设置

## 匹配模块 API

### 1. 获取推荐卡片
```http
GET /api/v1/matching/recommendations
```

**查询参数:**
- `type`: users/intents/all (默认: all)
- `latitude`: 纬度 (可选)
- `longitude`: 经度 (可选)
- `radius`: 搜索半径米数 (默认: 3000)
- `page`: 页码 (默认: 1)
- `page_size`: 每页数量 (默认: 20)

**响应:**
```json
{
  "code": 200,
  "data": {
    "users": [
      {
        "id": "uuid",
        "username": "李四",
        "avatar_url": "https://...",
        "age": 28,
        "bio": "简介",
        "distance": 1200,  // 距离（米）
        "match_score": 85,  // 匹配度（0-100）
        "tags": ["电影", "音乐"],
        "last_active_at": "2026-03-27T14:30:20.541Z"
      }
    ],
    "intents": [
      {
        "id": "uuid",
        "user": { /* 用户简略信息 */ },
        "type": "offline",
        "title": "今晚一起看电影",
        "description": "朝阳大悦城，最新上映的电影",
        "activity_type": "movie",
        "start_time": "2026-03-27T19:00:00.000Z",
        "location": { "latitude": 39.9042, "longitude": 116.4074 },
        "address": "北京市朝阳区朝阳大悦城",
        "match_radius": 3000,
        "tags": ["电影", "线下"],
        "distance": 800,
        "match_score": 90,
        "current_participants": 1,
        "max_participants": 4
      }
    ],
    "pagination": { /* 分页信息 */ }
  }
}
```

### 2. 滑动操作（喜欢/不喜欢）
```http
POST /api/v1/matching/swipes
```

**请求参数:**
```json
{
  "target_type": "user",  // user/intent
  "target_id": "uuid",
  "swipe_type": "like"  // like/super_like/dislike
}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "is_matched": false,  // 是否匹配成功
    "match_id": null,     // 匹配ID（如果匹配成功）
    "conversation_id": null  // 会话ID（如果匹配成功）
  }
}
```

### 3. 创建意图卡
```http
POST /api/v1/matching/intents
```

**请求参数:**
```json
{
  "type": "offline",  // online/offline
  "title": "今晚一起看电影",
  "description": "朝阳大悦城，最新上映的电影",
  "activity_type": "movie",
  "start_time": "2026-03-27T19:00:00.000Z",
  "end_time": "2026-03-27T21:00:00.000Z",
  "latitude": 39.9042,
  "longitude": 116.4074,
  "address": "北京市朝阳区朝阳大悦城",
  "city": "北京市",
  "district": "朝阳区",
  "match_radius": 3000,
  "max_participants": 4,
  "tags": ["电影", "线下", "社交"],
  "is_instant": false
}
```

**响应:** 返回创建的意图卡信息

### 4. 获取我的意图卡
```http
GET /api/v1/matching/intents/me
```

**查询参数:**
- `status`: active/expired/cancelled (默认: active)
- `page`: 页码
- `page_size`: 每页数量

**响应:** 返回意图卡列表

### 5. 更新意图卡
```http
PUT /api/v1/matching/intents/{intent_id}
```

**响应:** 返回更新后的意图卡

### 6. 删除意图卡
```http
DELETE /api/v1/matching/intents/{intent_id}
```

**响应:**
```json
{
  "code": 200,
  "message": "意图卡已删除"
}
```

### 7. 获取匹配列表
```http
GET /api/v1/matching/matches
```

**查询参数:**
- `type`: all/user/intent (默认: all)
- `status`: active/blocked/ended (默认: active)
- `page`: 页码
- `page_size`: 每页数量

**响应:** 返回匹配列表

## 聊天模块 API

### 1. 获取会话列表
```http
GET /api/v1/chat/conversations
```

**查询参数:**
- `page`: 页码 (默认: 1)
- `page_size`: 每页数量 (默认: 20)

**响应:**
```json
{
  "code": 200,
  "data": [
    {
      "id": "uuid",
      "match": {
        "id": "uuid",
        "user": { /* 匹配用户信息 */ },
        "intent": { /* 关联意图卡信息 */ },
        "match_type": "user_user",
        "match_score": 85,
        "created_at": "2026-03-27T10:30:20.541Z"
      },
      "last_message": {
        "id": "uuid",
        "content": "你好呀！",
        "type": "text",
        "sender_id": "uuid",
        "created_at": "2026-03-27T15:25:20.541Z"
      },
      "unread_count": 3,
      "is_blocked": false,
      "updated_at": "2026-03-27T15:25:20.541Z"
    }
  ],
  "pagination": { /* 分页信息 */ }
}
```

### 2. 获取会话详情
```http
GET /api/v1/chat/conversations/{conversation_id}
```

**响应:** 返回会话详情和消息列表

### 3. 获取消息历史
```http
GET /api/v1/chat/conversations/{conversation_id}/messages
```

**查询参数:**
- `before`: 时间戳（获取此时间之前的消息）
- `limit`: 消息数量 (默认: 50, 最大: 100)

**响应:**
```json
{
  "code": 200,
  "data": {
    "conversation": { /* 会话信息 */ },
    "messages": [
      {
        "id": "uuid",
        "sender": { /* 发送者简略信息 */ },
        "type": "text",
        "content": "你好！",
        "metadata": null,
        "reply_to": null,  // 回复的消息ID
        "is_read": true,
        "read_at": "2026-03-27T15:26:20.541Z",
        "is_recalled": false,
        "created_at": "2026-03-27T15:25:20.541Z"
      },
      {
        "id": "uuid",
        "sender": { /* 发送者简略信息 */ },
        "type": "image",
        "content": "https://oss.sixcolor.app/messages/uuid.jpg",
        "metadata": {
          "width": 1080,
          "height": 1920,
          "size": 1024000
        },
        "is_read": false,
        "created_at": "2026-03-27T15:26:20.541Z"
      }
    ],
    "has_more": true  // 是否有更多历史消息
  }
}
```

### 4. 发送消息
```http
POST /api/v1/chat/conversations/{conversation_id}/messages
```

**请求参数:**
```json
{
  "type": "text",  // text/image/location/voice
  "content": "消息内容",  // 文本内容或文件URL
  "metadata": {  // 元数据（可选）
    "reply_to": "message_id"  // 回复的消息ID
  }
}
```

**响应:** 返回发送的消息

### 5. 上传聊天图片/语音
```http
POST /api/v1/chat/upload
Content-Type: multipart/form-data
```

**表单字段:**
- `file`: 文件
- `type`: image/voice

**响应:**
```json
{
  "code": 200,
  "data": {
    "url": "https://oss.sixcolor.app/chat/uuid.jpg",
    "type": "image",
    "metadata": {
      "width": 1080,
      "height": 1920,
      "size": 1024000
    }
  }
}
```

### 6. 撤回消息
```http
POST /api/v1/chat/messages/{message_id}/recall
```

**响应:**
```json
{
  "code": 200,
  "message": "消息已撤回"
}
```

### 7. 标记消息已读
```http
POST /api/v1/chat/conversations/{conversation_id}/read
```

**响应:**
```json
{
  "code": 200,
  "message": "已标记为已读"
}
```

### 8. 拉黑用户
```http
POST /api/v1/chat/conversations/{conversation_id}/block
```

**响应:**
```json
{
  "code": 200,
  "message": "用户已拉黑"
}
```

## 房源模块 API

### 1. 选择身份
```http
POST /api/v1/housing/role
```

**请求参数:**
```json
{
  "role": "tenant"  // tenant/landlord
}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "role": "tenant",
    "selected_at": "2026-03-27T15:30:20.541Z"
  }
}
```

### 2. 获取房源列表（租客）
```http
GET /api/v1/housing/listings
```

**查询参数:**
- `city`: 城市
- `district`: 区域
- `min_rent`: 最低租金
- `max_rent`: 最高租金
- `housing_type`: 户型
- `rent_unit`: month/day (默认: month)
- `latitude`: 纬度
- `longitude`: 经度
- `radius`: 搜索半径 (米)
- `page`: 页码 (默认: 1)
- `page_size`: 每页数量 (默认: 20)
- `sort_by`: distance/rent/created_at (默认: distance)
- `sort_order`: asc/desc (默认: asc)

**响应:**
```json
{
  "code": 200,
  "data": [
    {
      "id": "uuid",
      "title": "朝阳区精装一居室",
      "description": "近地铁，采光好",
      "rent_amount": 4500.00,
      "rent_unit": "month",
      "housing_type": "1b1b",
      "area": 65.5,
      "location": {
        "latitude": 39.9042,
        "longitude": 116.4074
      },
      "address": "北京市朝阳区XX小区",
      "city": "北京市",
      "district": "朝阳区",
      "facilities": ["wifi", "washing_machine", "air_conditioner"],
      "landlord": {
        "id": "uuid",
        "username": "王房东",
        "avatar_url": "https://...",
        "is_verified": true
      },
      "photos": [
        { "url": "https://...", "is_main": true }
      ],
      "view_count": 125,
      "contact_count": 15,
      "distance": 1200,  // 距离（米）
      "created_at": "2026-03-27T10:30:20.541Z",
      "status": "active"
    }
  ],
  "pagination": { /* 分页信息 */ }
}
```

### 3. 获取房源详情
```http
GET /api/v1/housing/listings/{listing_id}
```

**响应:** 返回房源详细信息

### 4. 联系房东
```http
POST /api/v1/housing/listings/{listing_id}/contact
```

**请求参数:**
```json
{
  "message": "我对您的房源感兴趣，请问什么时候可以看房？"
}
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "conversation_id": "uuid",
    "inquiry_id": "uuid"
  }
}
```

### 5. 发布房源（房东）
```http
POST /api/v1/housing/listings
```

**请求参数:**
```json
{
  "title": "朝阳区精装一居室",
  "description": "近地铁，采光好，家具齐全",
  "rent_amount": 4500.00,
  "rent_unit": "month",
  "housing_type": "1b1b",
  "area": 65.5,
  "floor": 10,
  "total_floors": 18,
  "orientation": "south",
  "decoration": "精装",
  "latitude": 39.9042,
  "longitude": 116.4074,
  "address": "北京市朝阳区XX小区",
  "city": "北京市",
  "district": "朝阳区",
  "facilities": ["wifi", "washing_machine", "air_conditioner"]
}
```

**响应:** 返回创建的房源信息

### 6. 上传房源照片
```http
POST /api/v1/housing/listings/{listing_id}/photos
Content-Type: multipart/form-data
```

**表单字段:**
- `photos[]`: 多个图片文件

**响应:** 返回上传的照片信息

### 7. 获取我的房源（房东）
```http
GET /api/v1/housing/me/listings
```

**查询参数:**
- `status`: active/rented/offline (默认: active)
- `page`: 页码
- `page_size`: 每页数量

**响应:** 返回房源列表

### 8. 更新房源
```http
PUT /api/v1/housing/listings/{listing_id}
```

**响应:** 返回更新后的房源

### 9. 下架房源
```http
POST /api/v1/housing/listings/{listing_id}/deactivate
```

**响应:**
```json
{
  "code": 200,
  "message": "房源已下架"
}
```

### 10. 删除房源
```http
DELETE /api/v1/housing/listings/{listing_id}
```

**响应:**
```json
{
  "code": 200,
  "message": "房源已删除"
}
```

### 11. 获取房源咨询（房东）
```http
GET /api/v1/housing/inquiries
```

**查询参数:**
- `status`: pending/replied/closed (默认: pending)
- `page`: 页码
- `page_size`: 每页数量

**响应:** 返回咨询列表

## 系统模块 API

### 1. 举报
```http
POST /api/v1/reports
```

**请求参数:**
```json
{
  "target_type": "user",  // user/intent/housing/message
  "target_id": "uuid",
  "report_type": "harassment",  // 举报类型
  "description": "骚扰信息",
  "evidence_urls": ["https://..."]
}
```

**响应:**
```json
{
  "code": 200,
  "message": "举报已提交"
}
```

### 2. 获取通知列表
```http
GET /api/v1/notifications
```

**查询参数:**
- `is_read`: true/false (可选)
- `type`: 通知类型 (可选)
- `page`: 页码
- `page_size`: 每页数量

**响应:** 返回通知列表

### 3. 标记通知已读
```http
POST /api/v1/notifications/{notification_id}/read
```

**响应:**
```json
{
  "code": 200,
  "message": "已标记为已读"
}
```

### 4. 标记所有通知已读
```http
POST /api/v1/notifications/read-all
```

**响应:**
```json
{
  "code": 200,
  "message": "所有通知已标记为已读"
}
```

### 5. 获取应用配置
```http
GET /api/v1/config
```

**响应:**
```json
{
  "code": 200,
  "data": {
    "app_version": "1.0.0",
    "min_app_version": "1.0.0",
    "force_update": false,
    "maintenance": false,
    "maintenance_message": null,
    "features": {
      "housing_enabled": true,
      "intent_cards_enabled": true,
      "super_likes_enabled": true
    },
    "urls": {
      "privacy_policy": "https://...",
      "terms_of_service": "https://...",
      "customer_service": "https://..."
    }
  }
}
```

## WebSocket 事件

### 连接地址
```
wss://api.sixcolor.app/ws
```

### 认证
连接时需要在URL中传递token:
```
wss://api.sixcolor.app/ws?token={access_token}
```

### 事件列表

#### 1. 消息事件
- `message:new` - 新消息
- `message:read` - 消息已读
- `message:recalled` - 消息撤回

#### 2. 匹配事件
- `match:new` - 新匹配
- `match:super_like` - 收到超级喜欢

#### 3. 意图卡事件
- `intent:interested` - 有人对意图卡感兴趣
- `intent:matched` - 意图卡匹配成功

#### 4. 房源事件
- `housing:inquiry` - 收到房源咨询
- `housing:contacted` - 房源被联系

#### 5. 系统事件
- `system:notification` - 系统通知
- `system:maintenance` - 维护通知

## API 限流策略

### 1. 认证相关
- 短信验证码: 5次/小时/手机号
- 登录尝试: 10次/小时/IP
- 刷新令牌: 100次/天/用户

### 2. 匹配相关
- 滑动操作: 100次/小时/用户
- 获取推荐: 50次/小时/用户
- 创建意图卡: 10次/天/用户

### 3. 聊天相关
- 发送消息: 60次/分钟/用户
- 上传文件: 20次/小时/用户

### 4. 房源相关
- 搜索房源: 100次/小时/用户
- 发布房源: 5次/天/用户
- 联系房东: 20次/天/用户

## API 文档生成

使用 Swagger/OpenAPI 3.0 规范生成API文档:
- 文档地址: `/api/docs`
- JSON格式: `/api/docs-json`
- 实时测试: 支持在线测试API

## 错误码定义

| 错误码 | 说明 | HTTP状态码 |
|--------|------|------------|
| 1001 | 验证码错误 | 400 |
| 1002 | 验证码已过期 | 400 |
| 1003 | 手机号已注册 | 409 |
| 1004 | 账号未注册 | 404 |
| 1005 | 密码错误 | 401 |
| 1006 | 账号被封禁 | 403 |
| 2001 | 用户资料不完整 | 422 |
| 2002 | 昵称已存在 | 409 |
| 3001 | 匹配次数超限 | 429 |
| 3002 | 意图卡已过期 | 400 |
| 4001 | 消息发送失败 | 400 |
| 4002 | 对方已拉黑你 | 403 |
| 5001 | 房源发布失败 | 400 |
| 5002 | 身份选择冲突 | 409 |
| 9001 | 系统维护中 | 503 |
| 9002 | 请求过于频繁 | 429 |

这个API规范涵盖了六彩APP的所有核心功能，为前后端开发提供了清晰的接口定义。