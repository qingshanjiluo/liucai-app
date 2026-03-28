import {
  Entity,
  PrimaryGeneratedColumn,
  Column,
  CreateDateColumn,
  UpdateDateColumn,
  Index,
  OneToMany,
  OneToOne,
} from 'typeorm';
import { Point } from 'geojson';
import { UserAuthProvider } from './user-auth-provider.entity';
import { UserTag } from './user-tag.entity';
import { UserPhoto } from './user-photo.entity';
import { UserSetting } from './user-setting.entity';
import { Intent } from './intent.entity';
import { Swipe } from './swipe.entity';
import { Match } from './match.entity';
import { HousingRole } from './housing-role.entity';
import { Housing } from './housing.entity';

@Entity('users')
export class User {
  @PrimaryGeneratedColumn('uuid')
  id: string;

  @Column({ type: 'varchar', length: 20, unique: true, nullable: true })
  phone: string;

  @Column({ type: 'varchar', length: 255, unique: true, nullable: true })
  email: string;

  @Column({ type: 'varchar', length: 50, nullable: false })
  username: string;

  @Column({ type: 'varchar', length: 255, nullable: true })
  passwordHash: string;

  @Column({ type: 'text', nullable: true })
  avatarUrl: string;

  @Column({ type: 'varchar', length: 10, nullable: true })
  gender: string;

  @Column({ type: 'date', nullable: true })
  birthDate: Date;

  @Column({ type: 'integer', nullable: true })
  age: number;

  @Column({ type: 'text', nullable: true })
  bio: string;

  @Column({
    type: 'geometry',
    spatialFeatureType: 'Point',
    srid: 4326,
    nullable: true,
  })
  @Index({ spatial: true })
  location: Point;

  @Column({ type: 'varchar', length: 100, nullable: true })
  @Index()
  city: string;

  @Column({ type: 'varchar', length: 100, nullable: true })
  district: string;

  @Column({ type: 'varchar', length: 20, nullable: true })
  orientation: string;

  @Column({ type: 'varchar', length: 20, nullable: true })
  relationshipStatus: string;

  @Column({ type: 'boolean', default: false })
  isVerified: boolean;

  @Column({ type: 'boolean', default: true })
  isActive: boolean;

  @Column({ type: 'boolean', default: false })
  isBanned: boolean;

  @Column({ type: 'timestamp', nullable: true })
  lastLoginAt: Date;

  @CreateDateColumn({ type: 'timestamp' })
  createdAt: Date;

  @UpdateDateColumn({ type: 'timestamp' })
  updatedAt: Date;

  // 关系
  @OneToMany(() => UserAuthProvider, (authProvider) => authProvider.user)
  authProviders: UserAuthProvider[];

  @OneToMany(() => UserTag, (tag) => tag.user)
  tags: UserTag[];

  @OneToMany(() => UserPhoto, (photo) => photo.user)
  photos: UserPhoto[];

  @OneToOne(() => UserSetting, (setting) => setting.user)
  settings: UserSetting;

  @OneToMany(() => Intent, (intent) => intent.user)
  intents: Intent[];

  @OneToMany(() => Swipe, (swipe) => swipe.swiper)
  swipes: Swipe[];

  @OneToMany(() => Match, (match) => match.user1)
  matchesAsUser1: Match[];

  @OneToMany(() => Match, (match) => match.user2)
  matchesAsUser2: Match[];

  @OneToMany(() => HousingRole, (role) => role.user)
  housingRoles: HousingRole[];

  @OneToMany(() => Housing, (housing) => housing.landlord)
  housings: Housing[];
}