import { Controller, Get } from '@nestjs/common';
import { AppService } from './app.service';
import { ApiTags, ApiOperation, ApiResponse } from '@nestjs/swagger';

@ApiTags('system')
@Controller()
export class AppController {
  constructor(private readonly appService: AppService) {}

  @Get()
  @ApiOperation({ summary: '健康检查' })
  @ApiResponse({ status: 200, description: '服务正常运行' })
  getHello(): string {
    return this.appService.getHello();
  }

  @Get('health')
  @ApiOperation({ summary: '健康检查接口' })
  @ApiResponse({ status: 200, description: '服务健康状态' })
  healthCheck(): { status: string; timestamp: string } {
    return this.appService.healthCheck();
  }

  @Get('version')
  @ApiOperation({ summary: '获取应用版本' })
  @ApiResponse({ status: 200, description: '返回应用版本信息' })
  getVersion(): { version: string; name: string; environment: string } {
    return this.appService.getVersion();
  }
}