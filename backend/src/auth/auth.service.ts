import { Injectable, BadRequestException, UnauthorizedException, ConflictException } from '@nestjs/common';
import { ConfigService } from '@nestjs/config';
import { JwtService } from '@nestjs/jwt';
import * as bcrypt from 'bcrypt';
import { UsersService } from '../users/users.service';
import { NotificationsService } from '../notifications/notifications.service';
import { RegisterDto } from './dto/register.dto';
import { LoginDto } from './dto/login.dto';
import { RefreshTokenDto } from './dto/refresh-token.dto';
import { SmsSendDto } from './dto/sms-send.dto';
import { SmsVerifyDto } from './dto/sms-verify.dto';

@Injectable()
export class AuthService {
  constructor(
    private readonly usersService: UsersService,
    private readonly jwtService: JwtService,
    private readonly configService: ConfigService,
    private readonly notificationsService: NotificationsService,
  ) {}

  // 发送短信验证码
  async sendSmsVerificationCode(dto: SmsSendDto): Promise<{ expiresIn: number }> {
    // 这里应该集成阿里云短信服务
    // 暂时模拟发送
    const code = Math.floor(100000 + Math.random() * 900000).toString();
    const expiresIn = 300; // 5分钟

    // 存储验证码到Redis（这里简化）
    console.log(`发送短信验证码到 ${dto.phone}: ${code}`);

    // 实际应该调用 notificationsService.sendSms
    await this.notificationsService.sendSms(dto.phone, code, dto.type);

    return { expiresIn };
  }

  // 验证短信验证码
  async verifySmsCode(dto: SmsVerifyDto): Promise<boolean> {
    // 这里应该从Redis获取验证码并验证
    // 暂时模拟验证
    return dto.code === '123456'; // 测试用固定验证码
  }

  // 手机号注册
  async registerWithPhone(dto: RegisterDto) {
    // 检查手机号是否已注册
    const existingUser = await this.usersService.findByPhone(dto.phone);
    if (existingUser) {
      throw new ConflictException('手机号已注册');
    }

    // 验证短信验证码
    const isValid = await this.verifySmsCode({
      phone: dto.phone,
      code: dto.code,
    });
    if (!isValid) {
      throw new BadRequestException('验证码错误或已过期');
    }

    // 创建用户
    const user = await this.usersService.create({
      phone: dto.phone,
      password: dto.password,
      username: `用户${dto.phone.slice(-4)}`, // 默认用户名
    });

    // 生成令牌
    const tokens = await this.generateTokens(user.id);

    return {
      user: this.usersService.sanitizeUser(user),
      tokens,
      requiresProfileCompletion: true,
    };
  }

  // 手机号登录
  async loginWithPhone(dto: LoginDto) {
    const user = await this.usersService.findByPhone(dto.phone);
    if (!user) {
      throw new UnauthorizedException('账号或密码错误');
    }

    // 验证密码
    const isPasswordValid = await bcrypt.compare(dto.password, user.passwordHash);
    if (!isPasswordValid) {
      throw new UnauthorizedException('账号或密码错误');
    }

    // 检查账号状态
    if (!user.isActive) {
      throw new UnauthorizedException('账号已被禁用');
    }

    if (user.isBanned) {
      throw new UnauthorizedException('账号已被封禁');
    }

    // 更新最后登录时间
    await this.usersService.updateLastLogin(user.id);

    // 生成令牌
    const tokens = await this.generateTokens(user.id);

    return {
      user: this.usersService.sanitizeUser(user),
      tokens,
      requiresProfileCompletion: !user.isVerified,
    };
  }

  // 生成JWT令牌
  async generateTokens(userId: string) {
    const payload = { sub: userId };

    const accessToken = await this.jwtService.signAsync(payload, {
      expiresIn: this.configService.get('jwt.accessTokenExpiresIn'),
    });

    const refreshToken = await this.jwtService.signAsync(
      { sub: userId, type: 'refresh' },
      {
        expiresIn: this.configService.get('jwt.refreshTokenExpiresIn'),
      },
    );

    return {
      accessToken,
      refreshToken,
      expiresIn: 604800, // 7天
    };
  }

  // 刷新令牌
  async refreshTokens(dto: RefreshTokenDto) {
    try {
      const payload = await this.jwtService.verifyAsync(dto.refreshToken);
      if (payload.type !== 'refresh') {
        throw new UnauthorizedException('无效的刷新令牌');
      }

      const user = await this.usersService.findById(payload.sub);
      if (!user || !user.isActive) {
        throw new UnauthorizedException('用户不存在或已被禁用');
      }

      return await this.generateTokens(user.id);
    } catch (error) {
      throw new UnauthorizedException('刷新令牌无效或已过期');
    }
  }

  // 验证用户
  async validateUser(phone: string, password: string) {
    const user = await this.usersService.findByPhone(phone);
    if (!user) {
      return null;
    }

    const isPasswordValid = await bcrypt.compare(password, user.passwordHash);
    if (!isPasswordValid) {
      return null;
    }

    return this.usersService.sanitizeUser(user);
  }

  // 退出登录
  async logout(userId: string) {
    // 这里应该将令牌加入黑名单（使用Redis）
    // 暂时只返回成功
    return { success: true };
  }
}