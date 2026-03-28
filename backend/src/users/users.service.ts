import {
  Injectable,
  NotFoundException,
  BadRequestException,
  ConflictException,
} from '@nestjs/common';
import { InjectRepository } from '@nestjs/typeorm';
import { Repository } from 'typeorm';
import * as bcrypt from 'bcrypt';
import { User } from '../database/entities/user.entity';
import { UserSetting } from '../database/entities/user-setting.entity';
import { UserTag } from '../database/entities/user-tag.entity';
import { UserPhoto } from '../database/entities/user-photo.entity';
import { CreateUserDto } from './dto/create-user.dto';
import { UpdateUserDto } from './dto/update-user.dto';
import { UpdateSettingsDto } from './dto/update-settings.dto';

@Injectable()
export class UsersService {
  constructor(
    @InjectRepository(User)
    private readonly userRepository: Repository<User>,
    @InjectRepository(UserSetting)
    private readonly userSettingRepository: Repository<UserSetting>,
    @InjectRepository(UserTag)
    private readonly userTagRepository: Repository<UserTag>,
    @InjectRepository(UserPhoto)
    private readonly userPhotoRepository: Repository<UserPhoto>,
  ) {}

  // 创建用户
  async create(createUserDto: CreateUserDto): Promise<User> {
    // 检查手机号是否已存在
    if (createUserDto.phone) {
      const existingUser = await this.findByPhone(createUserDto.phone);
      if (existingUser) {
        throw new ConflictException('手机号已注册');
      }
    }

    // 检查邮箱是否已存在
    if (createUserDto.email) {
      const existingUser = await this.findByEmail(createUserDto.email);
      if (existingUser) {
        throw new ConflictException('邮箱已注册');
      }
    }

    // 哈希密码
    const passwordHash = createUserDto.password
      ? await bcrypt.hash(createUserDto.password, 10)
      : null;

    // 创建用户
    const user = this.userRepository.create({
      phone: createUserDto.phone,
      email: createUserDto.email,
      username: createUserDto.username,
      passwordHash,
      gender: createUserDto.gender,
      birthDate: createUserDto.birthDate,
      bio: createUserDto.bio,
      city: createUserDto.city,
      district: createUserDto.district,
      orientation: createUserDto.orientation,
      relationshipStatus: createUserDto.relationshipStatus,
    });

    // 计算年龄
    if (user.birthDate) {
      user.age = this.calculateAge(user.birthDate);
    }

    const savedUser = await this.userRepository.save(user);

    // 创建默认用户设置
    const defaultSettings = this.userSettingRepository.create({
      userId: savedUser.id,
    });
    await this.userSettingRepository.save(defaultSettings);

    // 添加标签
    if (createUserDto.tags && createUserDto.tags.length > 0) {
      const tags = createUserDto.tags.map((tagName) =>
        this.userTagRepository.create({
          userId: savedUser.id,
          tagName,
          tagType: 'interest',
        }),
      );
      await this.userTagRepository.save(tags);
    }

    return savedUser;
  }

  // 根据ID查找用户
  async findById(id: string): Promise<User | null> {
    return this.userRepository.findOne({
      where: { id },
      relations: ['settings', 'tags', 'photos'],
    });
  }

  // 根据手机号查找用户
  async findByPhone(phone: string): Promise<User | null> {
    return this.userRepository.findOne({
      where: { phone },
      relations: ['settings', 'tags', 'photos'],
    });
  }

  // 根据邮箱查找用户
  async findByEmail(email: string): Promise<User | null> {
    return this.userRepository.findOne({
      where: { email },
      relations: ['settings', 'tags', 'photos'],
    });
  }

  // 更新用户
  async update(id: string, updateUserDto: UpdateUserDto): Promise<User> {
    const user = await this.findById(id);
    if (!user) {
      throw new NotFoundException('用户不存在');
    }

    // 更新基本信息
    if (updateUserDto.username !== undefined) {
      user.username = updateUserDto.username;
    }
    if (updateUserDto.gender !== undefined) {
      user.gender = updateUserDto.gender;
    }
    if (updateUserDto.birthDate !== undefined) {
      user.birthDate = updateUserDto.birthDate;
      user.age = this.calculateAge(user.birthDate);
    }
    if (updateUserDto.bio !== undefined) {
      user.bio = updateUserDto.bio;
    }
    if (updateUserDto.orientation !== undefined) {
      user.orientation = updateUserDto.orientation;
    }
    if (updateUserDto.relationshipStatus !== undefined) {
      user.relationshipStatus = updateUserDto.relationshipStatus;
    }
    if (updateUserDto.city !== undefined) {
      user.city = updateUserDto.city;
    }
    if (updateUserDto.district !== undefined) {
      user.district = updateUserDto.district;
    }

    // 更新标签
    if (updateUserDto.tags !== undefined) {
      // 删除旧标签
      await this.userTagRepository.delete({ userId: id });

      // 添加新标签
      if (updateUserDto.tags.length > 0) {
        const tags = updateUserDto.tags.map((tagName) =>
          this.userTagRepository.create({
            userId: id,
            tagName,
            tagType: 'interest',
          }),
        );
        await this.userTagRepository.save(tags);
      }
    }

    user.updatedAt = new Date();
    return this.userRepository.save(user);
  }

  // 更新用户设置
  async updateSettings(id: string, dto: UpdateSettingsDto): Promise<UserSetting> {
    let settings = await this.userSettingRepository.findOne({
      where: { userId: id },
    });

    if (!settings) {
      settings = this.userSettingRepository.create({ userId: id });
    }

    // 更新设置
    if (dto.showAge !== undefined) settings.showAge = dto.showAge;
    if (dto.showLocation !== undefined) settings.showLocation = dto.showLocation;
    if (dto.showPhotos !== undefined) settings.showPhotos = dto.showPhotos;
    if (dto.allowStrangerMessages !== undefined)
      settings.allowStrangerMessages = dto.allowStrangerMessages;
    if (dto.allowSuperLikes !== undefined)
      settings.allowSuperLikes = dto.allowSuperLikes;
    if (dto.matchDistance !== undefined) settings.matchDistance = dto.matchDistance;
    if (dto.notificationEnabled !== undefined)
      settings.notificationEnabled = dto.notificationEnabled;
    if (dto.notificationSound !== undefined)
      settings.notificationSound = dto.notificationSound;
    if (dto.privacyLevel !== undefined) settings.privacyLevel = dto.privacyLevel;

    settings.updatedAt = new Date();
    return this.userSettingRepository.save(settings);
  }

  // 更新头像
  async updateAvatar(id: string, avatarUrl: string): Promise<User> {
    const user = await this.findById(id);
    if (!user) {
      throw new NotFoundException('用户不存在');
    }

    user.avatarUrl = avatarUrl;
    user.updatedAt = new Date();
    return this.userRepository.save(user);
  }

  // 添加用户照片
  async addPhoto(id: string, photoUrl: string, isAvatar = false): Promise<UserPhoto> {
    const user = await this.findById(id);
    if (!user) {
      throw new NotFoundException('用户不存在');
    }

    // 如果设置为头像，更新用户头像
    if (isAvatar) {
      await this.updateAvatar(id, photoUrl);
    }

    const photo = this.userPhotoRepository.create({
      userId: id,
      photoUrl,
      isAvatar,
      photoOrder: 0,
    });

    return this.userPhotoRepository.save(photo);
  }

  // 更新最后登录时间
  async updateLastLogin(id: string): Promise<void> {
    await this.userRepository.update(id, {
      lastLoginAt: new Date(),
      updatedAt: new Date(),
    });
  }

  // 删除用户
  async delete(id: string): Promise<void> {
    const result = await this.userRepository.delete(id);
    if (result.affected === 0) {
      throw new NotFoundException('用户不存在');
    }
  }

  // 清理用户信息（移除敏感信息）
  sanitizeUser(user: User): any {
    const { passwordHash, ...sanitizedUser } = user;
    return sanitizedUser;
  }

  // 计算年龄
  private calculateAge(birthDate: Date): number {
    const today = new Date();
    const birth = new Date(birthDate);
    let age = today.getFullYear() - birth.getFullYear();
    const monthDiff = today.getMonth() - birth.getMonth();
    
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < birth.getDate())) {
      age--;
    }
    
    return age;
  }
}