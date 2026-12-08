-- Обновляем пароль для админа
UPDATE [Users] 
SET [password_hash] = 'qwerty123' 
WHERE [username] = 'admin';

-- Обновляем пароль для обычного пользователя (Иван)
UPDATE [Users] 
SET [password_hash] = 'qwerty123' 
WHERE [username] = 'ivan';

-- (На всякий случай обновим и Елену, если она есть)
UPDATE [Users] 
SET [password_hash] = 'qwerty123' 
WHERE [username] = 'elena';
GO