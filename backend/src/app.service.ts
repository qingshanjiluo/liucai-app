import { Injectable } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';

@Injectable()
export class AppService {
  constructor(private readonly configService: ConfigService) {}

  getHello(): string {
    return '六彩APP后端服务正在运行 🚀';
  }

  healthCheck(): { status: string; timestamp: string } {
    return {
      status: 'healthy',
      timestamp: new Date().toISOString(),
    };
  }

  getVersion(): { version: string; name: string; environment: string } {
    return {
      version: this.configService.get('APP_VERSION', '1.0.0'),
      name: this.configService.get('APP_NAME', 'SixColor Backend'),
      environment: this.configService.get('NODE_ENV', 'development'),
    };
  }
}