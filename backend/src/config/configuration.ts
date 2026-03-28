import * as Joi from 'joi';

export default () => ({
  // 应用配置
  app: {
    name: process.env.APP_NAME || 'SixColor Backend',
    version: process.env.APP_VERSION || '1.0.0',
    port: parseInt(process.env.PORT || '3000', 10),
    nodeEnv: process.env.NODE_ENV || 'development',
    apiPrefix: process.env.API_PREFIX || '/api/v1',
    frontendUrl: process.env.FRONTEND_URL || 'http://localhost:3000',
    corsOrigin: process.env.CORS_ORIGIN
      ? process.env.CORS_ORIGIN.split(',')
      : ['http://localhost:3000', 'http://localhost:8081'],
  },

  // 数据库配置
  database: {
    host: process.env.DATABASE_HOST || 'localhost',
    port: parseInt(process.env.DATABASE_PORT || '5432', 10),
    username: process.env.DATABASE_USERNAME || 'postgres',
    password: process.env.DATABASE_PASSWORD || 'postgres',
    name: process.env.DATABASE_NAME || 'sixcolor',
    synchronize: process.env.DATABASE_SYNCHRONIZE === 'true',
    logging: process.env.DATABASE_LOGGING === 'true',
  },

  // Redis配置
  redis: {
    host: process.env.REDIS_HOST || 'localhost',
    port: parseInt(process.env.REDIS_PORT || '6379', 10),
    password: process.env.REDIS_PASSWORD || undefined,
    db: parseInt(process.env.REDIS_DB || '0', 10),
  },

  // JWT配置
  jwt: {
    secret: process.env.JWT_SECRET || 'your-super-secret-jwt-key',
    accessTokenExpiresIn: process.env.JWT_ACCESS_TOKEN_EXPIRES_IN || '7d',
    refreshTokenExpiresIn: process.env.JWT_REFRESH_TOKEN_EXPIRES_IN || '30d',
  },

  // 限流配置
  throttle: {
    ttl: parseInt(process.env.THROTTLE_TTL || '60', 10),
    limit: parseInt(process.env.THROTTLE_LIMIT || '100', 10),
  },

  // 短信服务配置
  sms: {
    aliyun: {
      accessKeyId: process.env.ALIYUN_SMS_ACCESS_KEY_ID || '',
      accessKeySecret: process.env.ALIYUN_SMS_ACCESS_KEY_SECRET || '',
      signName: process.env.ALIYUN_SMS_SIGN_NAME || '',
      templateCode: process.env.ALIYUN_SMS_TEMPLATE_CODE || '',
    },
  },

  // 第三方登录配置
  oauth: {
    wechat: {
      appId: process.env.WECHAT_APP_ID || '',
      appSecret: process.env.WECHAT_APP_SECRET || '',
    },
    qq: {
      appId: process.env.QQ_APP_ID || '',
      appSecret: process.env.QQ_APP_SECRET || '',
    },
    apple: {
      clientId: process.env.APPLE_CLIENT_ID || '',
      teamId: process.env.APPLE_TEAM_ID || '',
      keyId: process.env.APPLE_KEY_ID || '',
      privateKey: process.env.APPLE_PRIVATE_KEY || '',
    },
  },

  // 地图服务配置
  map: {
    amap: {
      webApiKey: process.env.AMAP_WEB_API_KEY || '',
    },
  },

  // 文件存储配置
  storage: {
    oss: {
      region: process.env.OSS_REGION || 'oss-cn-beijing',
      accessKeyId: process.env.OSS_ACCESS_KEY_ID || '',
      accessKeySecret: process.env.OSS_ACCESS_KEY_SECRET || '',
      bucket: process.env.OSS_BUCKET || 'sixcolor-app',
      endpoint: process.env.OSS_ENDPOINT || 'oss-cn-beijing.aliyuncs.com',
    },
  },

  // 推送服务配置
  push: {
    firebase: {
      projectId: process.env.FIREBASE_PROJECT_ID || '',
      privateKey: process.env.FIREBASE_PRIVATE_KEY || '',
      clientEmail: process.env.FIREBASE_CLIENT_EMAIL || '',
    },
  },

  // 日志配置
  log: {
    level: process.env.LOG_LEVEL || 'info',
    filePath: process.env.LOG_FILE_PATH || 'logs/app.log',
  },

  // Swagger配置
  swagger: {
    enabled: process.env.SWAGGER_ENABLED === 'true',
    title: process.env.SWAGGER_TITLE || 'SixColor API',
    description: process.env.SWAGGER_DESCRIPTION || '六彩APP后端API文档',
    version: process.env.SWAGGER_VERSION || '1.0.0',
  },
});

// 环境变量验证模式
export const validationSchema = Joi.object({
  // 应用配置
  NODE_ENV: Joi.string()
    .valid('development', 'production', 'test')
    .default('development'),
  PORT: Joi.number().default(3000),
  API_PREFIX: Joi.string().default('/api/v1'),
  CORS_ORIGIN: Joi.string().default('http://localhost:3000,http://localhost:8081'),

  // 数据库配置
  DATABASE_HOST: Joi.string().default('localhost'),
  DATABASE_PORT: Joi.number().default(5432),
  DATABASE_USERNAME: Joi.string().default('postgres'),
  DATABASE_PASSWORD: Joi.string().default('postgres'),
  DATABASE_NAME: Joi.string().default('sixcolor'),
  DATABASE_SYNCHRONIZE: Joi.boolean().default(false),
  DATABASE_LOGGING: Joi.boolean().default(true),

  // Redis配置
  REDIS_HOST: Joi.string().default('localhost'),
  REDIS_PORT: Joi.number().default(6379),
  REDIS_PASSWORD: Joi.string().optional(),
  REDIS_DB: Joi.number().default(0),

  // JWT配置
  JWT_SECRET: Joi.string().required(),
  JWT_ACCESS_TOKEN_EXPIRES_IN: Joi.string().default('7d'),
  JWT_REFRESH_TOKEN_EXPIRES_IN: Joi.string().default('30d'),

  // 限流配置
  THROTTLE_TTL: Joi.number().default(60),
  THROTTLE_LIMIT: Joi.number().default(100),

  // 短信服务配置
  ALIYUN_SMS_ACCESS_KEY_ID: Joi.string().optional(),
  ALIYUN_SMS_ACCESS_KEY_SECRET: Joi.string().optional(),
  ALIYUN_SMS_SIGN_NAME: Joi.string().optional(),
  ALIYUN_SMS_TEMPLATE_CODE: Joi.string().optional(),

  // 第三方登录配置
  WECHAT_APP_ID: Joi.string().optional(),
  WECHAT_APP_SECRET: Joi.string().optional(),
  QQ_APP_ID: Joi.string().optional(),
  QQ_APP_SECRET: Joi.string().optional(),
  APPLE_CLIENT_ID: Joi.string().optional(),
  APPLE_TEAM_ID: Joi.string().optional(),
  APPLE_KEY_ID: Joi.string().optional(),
  APPLE_PRIVATE_KEY: Joi.string().optional(),

  // 地图服务配置
  AMAP_WEB_API_KEY: Joi.string().optional(),

  // 文件存储配置
  OSS_REGION: Joi.string().optional(),
  OSS_ACCESS_KEY_ID: Joi.string().optional(),
  OSS_ACCESS_KEY_SECRET: Joi.string().optional(),
  OSS_BUCKET: Joi.string().optional(),
  OSS_ENDPOINT: Joi.string().optional(),

  // 推送服务配置
  FIREBASE_PROJECT_ID: Joi.string().optional(),
  FIREBASE_PRIVATE_KEY: Joi.string().optional(),
  FIREBASE_CLIENT_EMAIL: Joi.string().optional(),

  // 日志配置
  LOG_LEVEL: Joi.string()
    .valid('error', 'warn', 'info', 'debug', 'verbose')
    .default('info'),
  LOG_FILE_PATH: Joi.string().default('logs/app.log'),

  // Swagger配置
  SWAGGER_ENABLED: Joi.boolean().default(true),
  SWAGGER_TITLE: Joi.string().default('SixColor API'),
  SWAGGER_DESCRIPTION: Joi.string().default('六彩APP后端API文档'),
  SWAGGER_VERSION: Joi.string().default('1.0.0'),
});