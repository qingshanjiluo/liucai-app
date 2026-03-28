import { NestFactory } from '@nestjs/core';
import { ValidationPipe } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';
import { SwaggerModule, DocumentBuilder } from '@nestjs/swagger';
import helmet from 'helmet';
import compression from 'compression';
import cookieParser from 'cookie-parser';
import { AppModule } from './app.module';
import { HttpExceptionFilter } from './common/filters/http-exception.filter';
import { TransformInterceptor } from './common/interceptors/transform.interceptor';
import { Logger } from './common/utils/logger';

async function bootstrap() {
  const app = await NestFactory.create(AppModule, {
    logger: new Logger(),
  });

  const configService = app.get(ConfigService);

  // 安全中间件
  app.use(helmet());
  app.use(compression());
  app.use(cookieParser());

  // 全局前缀
  app.setGlobalPrefix(configService.get('API_PREFIX', '/api/v1'));

  // 全局管道
  app.useGlobalPipes(
    new ValidationPipe({
      whitelist: true,
      transform: true,
      forbidNonWhitelisted: true,
      transformOptions: {
        enableImplicitConversion: true,
      },
    }),
  );

  // 全局过滤器
  app.useGlobalFilters(new HttpExceptionFilter());

  // 全局拦截器
  app.useGlobalInterceptors(new TransformInterceptor());

  // CORS配置
  app.enableCors({
    origin: configService.get('CORS_ORIGIN', '*').split(','),
    credentials: true,
    methods: ['GET', 'POST', 'PUT', 'DELETE', 'PATCH', 'OPTIONS'],
    allowedHeaders: [
      'Content-Type',
      'Authorization',
      'X-Request-ID',
      'X-Device-ID',
      'X-Platform',
      'X-App-Version',
    ],
  });

  // Swagger配置
  if (configService.get('SWAGGER_ENABLED', false)) {
    const config = new DocumentBuilder()
      .setTitle(configService.get('SWAGGER_TITLE', 'SixColor API'))
      .setDescription(
        configService.get('SWAGGER_DESCRIPTION', '六彩APP后端API文档'),
      )
      .setVersion(configService.get('SWAGGER_VERSION', '1.0.0'))
      .addBearerAuth()
      .addTag('auth', '认证相关接口')
      .addTag('users', '用户相关接口')
      .addTag('matching', '匹配相关接口')
      .addTag('chat', '聊天相关接口')
      .addTag('housing', '房源相关接口')
      .addTag('system', '系统相关接口')
      .build();
    const document = SwaggerModule.createDocument(app, config);
    SwaggerModule.setup('api/docs', app, document);
  }

  const port = configService.get('PORT', 3000);
  await app.listen(port);

  console.log(`🚀 应用启动成功，端口: ${port}`);
  console.log(`📚 API文档: http://localhost:${port}/api/docs`);
  console.log(`🌐 环境: ${configService.get('NODE_ENV', 'development')}`);
}

bootstrap().catch((error) => {
  console.error('应用启动失败:', error);
  process.exit(1);
});