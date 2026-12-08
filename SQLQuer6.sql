-- =============================================
-- 1. ПОДГОТОВКА БАЗЫ ДАННЫХ
-- =============================================

-- Удаляем таблицы в правильном порядке, если они существуют
DROP TABLE IF EXISTS [UserReminders];
DROP TABLE IF EXISTS [UserFavoritePrograms];
DROP TABLE IF EXISTS [UserFavoriteChannels];
DROP TABLE IF EXISTS [Broadcasts];
DROP TABLE IF EXISTS [TvPrograms];
DROP TABLE IF EXISTS [Genres];
DROP TABLE IF EXISTS [Channels];
DROP TABLE IF EXISTS [Users];
GO

-- Таблица жанров
CREATE TABLE [Genres] (
  [id] INT IDENTITY(1,1) PRIMARY KEY,
  [name] NVARCHAR(255) NOT NULL
);
GO

-- Таблица каналов
CREATE TABLE [Channels] (
  [id] INT IDENTITY(1,1) PRIMARY KEY,
  [name] NVARCHAR(255) NOT NULL,
  [description] TEXT
);
GO

-- Таблица передач
CREATE TABLE [TvPrograms] (
  [id] INT IDENTITY(1,1) PRIMARY KEY,
  [title] NVARCHAR(255) NOT NULL,
  [description] TEXT,
  [age_rating] INT,
  [genre_id] INT
);
GO

-- Таблица расписания
CREATE TABLE [Broadcasts] (
  [id] INT IDENTITY(1,1) PRIMARY KEY,
  [channel_id] INT NOT NULL,
  [program_id] INT NOT NULL,
  [start_time] DATETIME2 NOT NULL,
  [end_time] DATETIME2 NOT NULL
);
GO

-- Таблица пользователей
CREATE TABLE [Users] (
  [id] INT IDENTITY(1,1) PRIMARY KEY,
  [username] NVARCHAR(255) NOT NULL UNIQUE,
  [email] NVARCHAR(255) NOT NULL UNIQUE,
  [password_hash] NVARCHAR(255) NOT NULL,
  [role] NVARCHAR(50) NOT NULL,
  [created_at] DATETIME2 NOT NULL
);
GO

-- Таблица избранных каналов (БЕЗ внешних ключей на Users, как просил преподаватель)
CREATE TABLE [UserFavoriteChannels] (
  [user_id] INT NOT NULL,
  [channel_id] INT NOT NULL,
  PRIMARY KEY ([user_id], [channel_id])
);
GO

-- Таблица избранных передач (БЕЗ внешних ключей на Users)
CREATE TABLE [UserFavoritePrograms] (
  [user_id] INT NOT NULL,
  [program_id] INT NOT NULL,
  PRIMARY KEY ([user_id], [program_id])
);
GO

-- Таблица напоминаний (БЕЗ внешних ключей на Users)
CREATE TABLE [UserReminders] (
  [id] INT IDENTITY(1,1) PRIMARY KEY,
  [user_id] INT NOT NULL,
  [broadcast_id] INT NOT NULL,
  [created_at] DATETIME2 NOT NULL
);
GO

-- =============================================
-- 2. ЗАПОЛНЕНИЕ СПРАВОЧНИКОВ
-- =============================================

-- Жанры
INSERT INTO [Genres] ([name]) VALUES
(N'Новости'), (N'Кино'), (N'Сериал'), (N'Спорт'), (N'Детское'),
(N'Развлекательное'), (N'Документальное'), (N'Ток-шоу');
GO

-- 14 Каналов
INSERT INTO [Channels] ([name], [description]) VALUES
(N'Первый', N'Первый федеральный канал'),
(N'Россия 1', N'Всероссийский государственный телеканал'),
(N'СТС', N'Развлекательный телеканал'),
(N'НТВ', N'Новостной и развлекательный телеканал'),
(N'ТНТ', N'Развлекательный телеканал'),
(N'Пятый канал', N'Информационно-развлекательный канал'),
(N'Рен ТВ', N'Развлекательный телеканал'),
(N'Звезда', N'Патриотический телеканал'),
(N'ТВ-3', N'Мистика и сериалы'),
(N'Пятница!', N'Развлекательный телеканал'),
(N'Матч ТВ', N'Спортивный телеканал'),
(N'Культура', N'Культурно-просветительский'),
(N'Муз-ТВ', N'Музыкальный телеканал'),
(N'Ю', N'Развлекательный телеканал для молодёжи');
GO

-- Передачи (добавлены новые, в т.ч. с tv.mail.ru)
INSERT INTO [TvPrograms] ([title], [description], [age_rating], [genre_id]) VALUES
-- Новости (Genre 1)
(N'Вести', N'Главные новости дня', 16, 1),
(N'Сегодня', N'Итоговый выпуск новостей', 16, 1),
(N'Время', N'Информационно-аналитическая программа', 16, 1),
-- Кино (Genre 2)
(N'Ирония судьбы', N'Советская комедия', 6, 2),
(N'Москва слезам не верит', N'Легендарная драма', 12, 2),
(N'Кин-дза-дза!', N'Фантастическая комедия', 12, 2),
(N'Ворошиловский стрелок', N'Драма', 16, 2),
(N'Ледниковый период', N'Премьера сезона', 6, 2),
-- Сериалы (Genre 3)
(N'След', N'Детективный сериал', 16, 3),
(N'Возвращение Мухтара', N'Сериал о милиции', 12, 3),
(N'Кухня', N'Комедийный сериал', 12, 3),
(N'Мосгаз', N'Исторический детектив', 16, 3),
(N'Уральские пельмени', N'Юмористическое шоу', 16, 3),
-- Спорт (Genre 4)
(N'Футбол. Лига Чемпионов', N'Прямая трансляция матча', 12, 4),
(N'Хоккей. КХЛ', N'Регулярный чемпионат', 12, 4),
(N'Формула-1. Гран-при', N'Автогонки', 6, 4),
(N'Баскетбол. Единая лига ВТБ', N'Прямая трансляция', 12, 4),
-- Детское (Genre 5)
(N'Смешарики', N'Анимационный сериал', 0, 5),
(N'Фиксики', N'Познавательный мультсериал', 0, 5),
(N'Ну, погоди!', N'Классический мультфильм', 0, 5),
(N'Маша и медведь', N'Анимационный сериал', 0, 5),
-- Развлекательное (Genre 6)
(N'Квартирный вопрос', N'Программа о ремонте', 0, 6),
(N'Поле чудес', N'Капитал-шоу', 0, 6),
(N'Что? Где? Когда?', N'Интеллектуальная игра', 12, 6),
(N'Женский стендап', N'Юмористическое шоу', 18, 6),
(N'Экстрасенсы. Битва сильнейших', N'Мистическое шоу', 16, 6),
(N'Голос', N'Музыкальное шоу', 12, 6),
-- Документальное (Genre 7)
(N'В мире животных', N'Документальный цикл о природе', 0, 7),
(N'Секреты Луны', N'Научно-популярный фильм', 12, 7),
(N'Криминальная Россия', N'Документальный детектив', 16, 7),
-- Ток-шоу (Genre 8)
(N'Место встречи', N'Общественно-политическое ток-шоу', 16, 8),
(N'Пусть говорят', N'Ток-шоу', 16, 8),
(N'Время покажет', N'Общественно-политическое ток-шоу', 16, 8);
GO

-- =============================================
-- 3. ГЕНЕРАЦИЯ РАСПИСАНИЯ (с 1 по 31 декабря 2026)
-- =============================================

-- Очищаем расписание перед генерацией
DELETE FROM [Broadcasts];
DBCC CHECKIDENT ('[Broadcasts]', RESEED, 0);

DECLARE @CurrentDate DATE = '2026-12-01';
DECLARE @EndDate DATE = '2026-12-31';
DECLARE @ChannelId INT = 1;
DECLARE @MinuteStep INT;
DECLARE @ProgramId INT;

-- Цикл по дням
WHILE @CurrentDate <= @EndDate
BEGIN
    SET @ChannelId = 1;
    
    -- Цикл по 14 каналам
    WHILE @ChannelId <= 14
    BEGIN
        SET @MinuteStep = 0;

        -- 48 слотов по 30 минут (24 часа)
        WHILE @MinuteStep < 48
        BEGIN
            -- Выбираем передачу в зависимости от канала (тематика)
            -- ID передач соответствуют порядку вставки выше
            IF @ChannelId = 1 -- Первый (Новости, Кино, Ток-шоу)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 6 + 1, 1, 3, 4, 5, 32, 33)
            ELSE IF @ChannelId = 2 -- Россия 1 (Новости, Кино, Ток-шоу)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 5 + 1, 1, 4, 5, 32, 34)
            ELSE IF @ChannelId = 3 -- СТС (Мультики, Комедии)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 5 + 1, 14, 15, 17, 22, 23)
            ELSE IF @ChannelId = 4 -- НТВ (Новости, Детективы, Ток-шоу)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 5 + 1, 2, 9, 10, 32, 33)
            ELSE IF @ChannelId = 5 -- ТНТ (Комедии, Шоу)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 5 + 1, 11, 13, 26, 27, 28)
            ELSE IF @ChannelId = 6 -- Пятый (Детективы)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 3 + 1, 9, 10, 12)
            ELSE IF @ChannelId = 7 -- Рен ТВ (Мистика, Криминал)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 3 + 1, 27, 30, 31)
            ELSE IF @ChannelId = 8 -- Звезда (Патриотика, Кино)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 3 + 1, 3, 4, 6)
            ELSE IF @ChannelId = 9 -- ТВ-3 (Мистика, Фантастика)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 3 + 1, 5, 27, 29)
            ELSE IF @ChannelId = 10 -- Пятница! (Шоу)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 3 + 1, 24, 26, 28)
            ELSE IF @ChannelId = 11 -- Матч ТВ (Спорт)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 4 + 1, 14, 15, 16, 17)
            ELSE IF @ChannelId = 12 -- Культура (Документалки)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 3 + 1, 29, 30, 31)
            ELSE IF @ChannelId = 13 -- Муз-ТВ (Музыка, Шоу)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 3 + 1, 26, 28, 23)
            ELSE IF @ChannelId = 14 -- Ю (Мультики, Шоу)
                SET @ProgramId = CHOOSE(ABS(CHECKSUM(NEWID())) % 4 + 1, 18, 19, 20, 24)
            ELSE
                SET @ProgramId = 1;

            -- Вставляем запись
            INSERT INTO [Broadcasts] ([channel_id], [program_id], [start_time], [end_time])
            VALUES (
                @ChannelId,
                @ProgramId,
                DATEADD(minute, @MinuteStep * 30, CAST(@CurrentDate AS DATETIME2)),
                DATEADD(minute, (@MinuteStep + 1) * 30, CAST(@CurrentDate AS DATETIME2))
            );

            SET @MinuteStep = @MinuteStep + 1;
        END
        
        SET @ChannelId = @ChannelId + 1;
    END

    SET @CurrentDate = DATEADD(day, 1, @CurrentDate);
END
GO

-- =============================================
-- 4. ТЕСТОВЫЕ ПОЛЬЗОВАТЕЛИ
-- =============================================

INSERT INTO [Users] ([username], [email], [password_hash], [role], [created_at]) VALUES
(N'admin', N'admin@tvguide.ru', N'qwerty123', N'admin', SYSDATETIME()),
(N'ivan', N'ivan@mail.ru', N'qwerty123', N'user', SYSDATETIME());
GO

PRINT 'База данных успешно создана и заполнена!';