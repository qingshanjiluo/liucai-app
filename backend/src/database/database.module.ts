import { Module } from '@nestjs/common';
import { TypeOrmModule } from '@nestjs/typeorm';
import { ConfigModule, ConfigService } from '@nestjs/config';
import { User } from './entities/user.entity';
import { UserAuthProvider } from './entities/user-auth-provider.entity';
import { UserTag } from './entities/user-tag.entity';
import { UserPhoto } from './entities/user-photo.entity';
import { UserSetting } from './entities/user-setting.entity';
import { Intent } from './entities/intent.entity';
import { IntentTag } from './entities/intent-tag.entity';
import { Swipe } from './entities/swipe.entity';
import { Match } from './entities/match.entity';
import { Conversation } from './entities/conversation.entity';
import { Message } from './entities/message.entity';
import { MessageStatus } from './entities/message-status.entity';
import { HousingRole } from './entities/housing-role.entity';
import { Housing } from './entities/housing.entity';
import { HousingPhoto } from './entities/housing-photo.entity';
import { HousingInquiry } from './entities/housing-inquiry.entity';
import { Report } from './entities/report.entity';
import { Notification } from './entities/notification.entity';
import { AuditLog } from './entities/audit-log.entity';

@Module({
  imports: [
    TypeOrmModule.forRootAsync({
      imports: [ConfigModule],
      inject: [ConfigService],
      useFactory: (configService: ConfigService) => ({
        type: 'postgres',
        host: configService.get('database.host'),
        port: configService.get('database.port'),
        username: configService.get('database.username'),
        password: configService.get('database.password'),
        database: configService.get('database.name'),
        entities: [
          User,
          UserAuthProvider,
          UserTag,
          UserPhoto,
          UserSetting,
          Intent,
          IntentTag,
          Swipe,
          Match,
          Conversation,
          Message,
          MessageStatus,
          HousingRole,
          Housing,
          HousingPhoto,
          HousingInquiry,
          Report,
          Notification,
          AuditLog,
        ],
        synchronize: configService.get('database.synchronize'),
        logging: configService.get('database.logging'),
        migrations: ['src/database/migrations/*.ts'],
        migrationsTableName: 'migrations',
        cli: {
          migrationsDir: 'src/database/migrations',
        },
        extra: {
          max: 20, // 连接池最大连接数
          connectionTimeoutMillis: 5000,
        },
      }),
    }),
    TypeOrmModule.forFeature([
      User,
      UserAuthProvider,
      UserTag,
      UserPhoto,
      UserSetting,
      Intent,
      IntentTag,
      Swipe,
      Match,
      Conversation,
      Message,
      MessageStatus,
      HousingRole,
      Housing,
      HousingPhoto,
      HousingInquiry,
      Report,
      Notification,
      AuditLog,
    ]),
  ],
  exports: [TypeOrmModule],
})
export class DatabaseModule {}