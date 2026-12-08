DROP TABLE IF EXISTS [UserReminders];
DROP TABLE IF EXISTS [UserFavoritePrograms];
DROP TABLE IF EXISTS [UserFavoriteChannels];
DROP TABLE IF EXISTS [Broadcasts];
DROP TABLE IF EXISTS [TvPrograms];
DROP TABLE IF EXISTS [Genres];
DROP TABLE IF EXISTS [Channels];
DROP TABLE IF EXISTS [Users];
GO

CREATE TABLE [Users] (
  [id] integer IDENTITY(1,1) PRIMARY KEY,
  [username] nvarchar(255) NOT NULL,
  [email] nvarchar(255) NOT NULL,
  [password_hash] nvarchar(255) NOT NULL,
  [role] nvarchar(255) NOT NULL,
  [created_at] datetime2 NOT NULL
)
GO

CREATE TABLE [Channels] (
  [id] integer IDENTITY(1,1) PRIMARY KEY,
  [name] nvarchar(255) NOT NULL,
  [description] text
)
GO

CREATE TABLE [Genres] (
  [id] integer IDENTITY(1,1) PRIMARY KEY,
  [name] nvarchar(255) NOT NULL
)
GO

CREATE TABLE [TvPrograms] (
  [id] integer IDENTITY(1,1) PRIMARY KEY,
  [title] nvarchar(255) NOT NULL,
  [description] text,
  [age_rating] integer,
  [genre_id] integer NOT NULL
)
GO

CREATE TABLE [Broadcasts] (
  [id] integer IDENTITY(1,1) PRIMARY KEY,
  [channel_id] integer NOT NULL,
  [program_id] integer NOT NULL,
  [start_time] datetime2 NOT NULL,
  [end_time] datetime2 NOT NULL
)
GO

CREATE TABLE [UserFavoriteChannels] (
  [user_id] integer NOT NULL,
  [channel_id] integer NOT NULL,
  PRIMARY KEY ([user_id], [channel_id])
)
GO

CREATE TABLE [UserFavoritePrograms] (
  [user_id] integer NOT NULL,
  [program_id] integer NOT NULL,
  PRIMARY KEY ([user_id], [program_id])
)
GO

CREATE TABLE [UserReminders] (
  [id] integer IDENTITY(1,1) PRIMARY KEY,
  [user_id] integer NOT NULL,
  [broadcast_id] integer NOT NULL,
  [created_at] datetime2 NOT NULL
)
GO

ALTER TABLE [TvPrograms] ADD CONSTRAINT [FK_TvPrograms_Genres] 
FOREIGN KEY ([genre_id]) REFERENCES [Genres] ([id]) ON DELETE CASCADE
GO

ALTER TABLE [Broadcasts] ADD CONSTRAINT [FK_Broadcasts_Channels] 
FOREIGN KEY ([channel_id]) REFERENCES [Channels] ([id]) ON DELETE CASCADE
GO

ALTER TABLE [Broadcasts] ADD CONSTRAINT [FK_Broadcasts_TvPrograms] 
FOREIGN KEY ([program_id]) REFERENCES [TvPrograms] ([id]) ON DELETE CASCADE
GO

ALTER TABLE [UserFavoriteChannels] ADD CONSTRAINT [FK_UserFavChannels_Users] 
FOREIGN KEY ([user_id]) REFERENCES [Users] ([id]) ON DELETE CASCADE
GO

ALTER TABLE [UserFavoriteChannels] ADD CONSTRAINT [FK_UserFavChannels_Channels] 
FOREIGN KEY ([channel_id]) REFERENCES [Channels] ([id]) ON DELETE CASCADE
GO

ALTER TABLE [UserFavoritePrograms] ADD CONSTRAINT [FK_UserFavPrograms_Users] 
FOREIGN KEY ([user_id]) REFERENCES [Users] ([id]) ON DELETE CASCADE
GO

ALTER TABLE [UserFavoritePrograms] ADD CONSTRAINT [FK_UserFavPrograms_TvPrograms] 
FOREIGN KEY ([program_id]) REFERENCES [TvPrograms] ([id]) ON DELETE CASCADE
GO

ALTER TABLE [UserReminders] ADD CONSTRAINT [FK_UserReminders_Users] 
FOREIGN KEY ([user_id]) REFERENCES [Users] ([id]) ON DELETE CASCADE
GO

ALTER TABLE [UserReminders] ADD CONSTRAINT [FK_UserReminders_Broadcasts] 
FOREIGN KEY ([broadcast_id]) REFERENCES [Broadcasts] ([id]) ON DELETE CASCADE
GO