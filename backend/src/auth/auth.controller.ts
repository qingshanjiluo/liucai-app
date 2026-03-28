import {
  Controller,
  Post,
  Body,
  UseGuards,
  Request,
  HttpCode,
  HttpStatus,
} from '@nestjs/common';
import {
  ApiTags,
  ApiOperation,
  ApiResponse,
  ApiBearerAuth,
} from '@nestjs/swagger';
import { AuthService } from './auth.service';
import { LocalAuthGuard } from './guards/local-auth.guard';
import { JwtAuthGuard } from './guards/jwt-auth.guard';
import { RegisterDto } from './dto/register.dto';
import { LoginDto } from './dto/login.dto';
import { RefreshTokenDto } from './dto/refresh-token.dto';
import { SmsSendDto } from './dto/sms-send.dto';
import { SmsVerifyDto } from './dto/sms-verify.dto';

@ApiTags('auth')
@Controller('auth')
export class AuthController {
  constructor(private readonly authService: AuthService) {}

  @Post('sms/send')
  @ApiOperation({ summary: '发送短信验证码' })
  @ApiResponse({ status: 200, description: '验证码已发送' })
  async sendSmsVerificationCode(@Body() dto: SmsSendDto) {
    return this.authService.sendSmsVerificationCode(dto);
  }

  @Post('register/phone')
  @ApiOperation({ summary: '手机号注册' })
  @ApiResponse({ status: 201, description: '注册成功' })
  async registerWithPhone(@Body() dto: RegisterDto) {
    return this.authService.registerWithPhone(dto);
  }

  @Post('login/phone')
  @HttpCode(HttpStatus.OK)
  @ApiOperation({ summary: '手机号登录' })
  @ApiResponse({ status: 200, description: '登录成功' })
  async loginWithPhone(@Body() dto: LoginDto) {
    return this.authService.loginWithPhone(dto);
  }

  @UseGuards(LocalAuthGuard)
  @Post('login')
  @HttpCode(HttpStatus.OK)
  @ApiOperation({ summary: '用户名密码登录' })
  @ApiResponse({ status: 200, description: '登录成功' })
  async login(@Request() req) {
    const tokens = await this.authService.generateTokens(req.user.id);
    return {
      user: req.user,
      tokens,
    };
  }

  @Post('refresh')
  @HttpCode(HttpStatus.OK)
  @ApiOperation({ summary: '刷新令牌' })
  @ApiResponse({ status: 200, description: '令牌刷新成功' })
  async refreshTokens(@Body() dto: RefreshTokenDto) {
    return this.authService.refreshTokens(dto);
  }

  @UseGuards(JwtAuthGuard)
  @Post('logout')
  @ApiBearerAuth()
  @ApiOperation({ summary: '退出登录' })
  @ApiResponse({ status: 200, description: '退出成功' })
  async logout(@Request() req) {
    return this.authService.logout(req.user.id);
  }

  @Post('sms/verify')
  @ApiOperation({ summary: '验证短信验证码' })
  @ApiResponse({ status: 200, description: '验证码正确' })
  async verifySmsCode(@Body() dto: SmsVerifyDto) {
    const isValid = await this.authService.verifySmsCode(dto);
    return { valid: isValid };
  }
}