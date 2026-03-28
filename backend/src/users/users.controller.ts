import {
  Controller,
  Get,
  Put,
  Post,
  Body,
  Param,
  UseGuards,
  Request,
  UploadedFile,
  UseInterceptors,
  ParseFilePipe,
  MaxFileSizeValidator,
  FileTypeValidator,
} from '@nestjs/common';
import { FileInterceptor } from '@nestjs/platform-express';
import {
  ApiTags,
  ApiOperation,
  ApiResponse,
  ApiBearerAuth,
  ApiConsumes,
} from '@nestjs/swagger';
import { JwtAuthGuard } from '../auth/guards/jwt-auth.guard';
import { UsersService } from './users.service';
import { UpdateUserDto } from './dto/update-user.dto';
import { UpdateSettingsDto } from './dto/update-settings.dto';

@ApiTags('users')
@Controller('users')
@ApiBearerAuth()
@UseGuards(JwtAuthGuard)
export class UsersController {
  constructor(private readonly usersService: UsersService) {}

  @Get('me')
  @ApiOperation({ summary: '获取当前用户信息' })
  @ApiResponse({ status: 200, description: '返回用户信息' })
  async getCurrentUser(@Request() req) {
    const user = await this.usersService.findById(req.user.id);
    return this.usersService.sanitizeUser(user);
  }

  @Put('me')
  @ApiOperation({ summary: '更新当前用户资料' })
  @ApiResponse({ status: 200, description: '更新成功' })
  async updateCurrentUser(@Request() req, @Body() updateUserDto: UpdateUserDto) {
    const user = await this.usersService.update(req.user.id, updateUserDto);
    return this.usersService.sanitizeUser(user);
  }

  @Get('me/settings')
  @ApiOperation({ summary: '获取当前用户设置' })
  @ApiResponse({ status: 200, description: '返回用户设置' })
  async getCurrentUserSettings(@Request() req) {
    const user = await this.usersService.findById(req.user.id);
    return user.settings;
  }

  @Put('me/settings')
  @ApiOperation({ summary: '更新当前用户设置' })
  @ApiResponse({ status: 200, description: '更新成功' })
  async updateCurrentUserSettings(
    @Request() req,
    @Body() updateSettingsDto: UpdateSettingsDto,
  ) {
    return this.usersService.updateSettings(req.user.id, updateSettingsDto);
  }

  @Post('me/avatar')
  @ApiOperation({ summary: '上传用户头像' })
  @ApiConsumes('multipart/form-data')
  @UseInterceptors(FileInterceptor('avatar'))
  async uploadAvatar(
    @Request() req,
    @UploadedFile(
      new ParseFilePipe({
        validators: [
          new MaxFileSizeValidator({ maxSize: 5 * 1024 * 1024 }), // 5MB
          new FileTypeValidator({ fileType: 'image/*' }),
        ],
      }),
    )
    file: Express.Multer.File,
  ) {
    // 这里应该上传到云存储并返回URL
    // 暂时模拟返回URL
    const avatarUrl = `https://oss.sixcolor.app/avatars/${req.user.id}/${file.originalname}`;
    const user = await this.usersService.updateAvatar(req.user.id, avatarUrl);
    return this.usersService.sanitizeUser(user);
  }

  @Post('me/photos')
  @ApiOperation({ summary: '上传用户相册照片' })
  @ApiConsumes('multipart/form-data')
  @UseInterceptors(FileInterceptor('photos'))
  async uploadPhoto(
    @Request() req,
    @UploadedFile(
      new ParseFilePipe({
        validators: [
          new MaxFileSizeValidator({ maxSize: 10 * 1024 * 1024 }), // 10MB
          new FileTypeValidator({ fileType: 'image/*' }),
        ],
      }),
    )
    file: Express.Multer.File,
  ) {
    // 这里应该上传到云存储并返回URL
    const photoUrl = `https://oss.sixcolor.app/photos/${req.user.id}/${file.originalname}`;
    const photo = await this.usersService.addPhoto(req.user.id, photoUrl);
    return photo;
  }

  @Get(':id')
  @ApiOperation({ summary: '获取用户信息（公开）' })
  @ApiResponse({ status: 200, description: '返回用户公开信息' })
  async getUser(@Param('id') id: string) {
    const user = await this.usersService.findById(id);
    if (!user) {
      throw new NotFoundException('用户不存在');
    }

    // 根据隐私设置返回不同的信息
    const sanitizedUser = this.usersService.sanitizeUser(user);
    
    // 移除敏感信息
    delete sanitizedUser.phone;
    delete sanitizedUser.email;
    
    // 根据设置隐藏信息
    if (user.settings && !user.settings.showAge) {
      delete sanitizedUser.age;
      delete sanitizedUser.birthDate;
    }
    
    if (user.settings && !user.settings.showLocation) {
      delete sanitizedUser.location;
      delete sanitizedUser.city;
      delete sanitizedUser.district;
    }
    
    if (user.settings && !user.settings.showPhotos) {
      delete sanitizedUser.photos;
    }

    return sanitizedUser;
  }
}