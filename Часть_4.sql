/* ==================================================================
   Курсовая работа по МДК.05.01
   База данных учёта материальных ценностей
   СУБД: Microsoft SQL Server 2022. Язык: T-SQL.

   ЧАСТЬ 4. Администрирование базы данных:
   разграничение доступа, авторизация, резервное копирование,
   безопасность SQL Server Agent.
   Выполнять на базе «УчётМЦ» с правами sysadmin.
   ================================================================== */
USE [УчётМЦ];
GO

/* ==================================================================
   1. РАЗГРАНИЧЕНИЕ ДОСТУПА — РОЛИ БАЗЫ ДАННЫХ
   ================================================================== */

-- Прикладные роли соответствуют категориям пользователей системы.
IF DATABASE_PRINCIPAL_ID(N'роль_Администратор') IS NULL CREATE ROLE роль_Администратор;
IF DATABASE_PRINCIPAL_ID(N'роль_Бухгалтер')     IS NULL CREATE ROLE роль_Бухгалтер;
IF DATABASE_PRINCIPAL_ID(N'роль_МОЛ')           IS NULL CREATE ROLE роль_МОЛ;
IF DATABASE_PRINCIPAL_ID(N'роль_Аудитор')       IS NULL CREATE ROLE роль_Аудитор;
GO

/* ---------- 1.1. Администратор: полный доступ ---------- */
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO роль_Администратор;
GRANT EXECUTE                        ON SCHEMA::dbo TO роль_Администратор;
GRANT VIEW DEFINITION, ALTER         ON SCHEMA::dbo TO роль_Администратор;
GRANT BACKUP DATABASE, BACKUP LOG                   TO роль_Администратор;
GO

/* ---------- 1.2. Бухгалтер-оператор ----------
   Чтение всех операционных данных, выполнение процедур движения
   (за счёт цепочки владения процедуры не требуют прямых прав на
   таблицу ДвижениеМЦ), прямой ввод документов и инвентаризации.    */
GRANT SELECT  ON SCHEMA::dbo TO роль_Бухгалтер;
GRANT EXECUTE ON SCHEMA::dbo TO роль_Бухгалтер;
GRANT INSERT, UPDATE ON dbo.ДокументПоступления  TO роль_Бухгалтер;
GRANT INSERT, UPDATE ON dbo.СтрокаПоступления    TO роль_Бухгалтер;
GRANT INSERT, UPDATE ON dbo.Инвентаризация        TO роль_Бухгалтер;
GRANT INSERT, UPDATE ON dbo.СтрокаИнвентаризации  TO роль_Бухгалтер;
GRANT INSERT, UPDATE ON dbo.МатериальнаяЦенность  TO роль_Бухгалтер;
-- Явные запреты (DENY имеет приоритет над GRANT):
DENY  SELECT, INSERT, UPDATE, DELETE ON dbo.Пользователь TO роль_Бухгалтер;  -- учётные записи и хеши
DENY  SELECT, INSERT, UPDATE, DELETE ON dbo.Роль          TO роль_Бухгалтер;
DENY  DELETE ON dbo.ДвижениеМЦ   TO роль_Бухгалтер;  -- история движений неизменяема
DENY  DELETE ON dbo.АктСписания  TO роль_Бухгалтер;
DENY  DELETE, UPDATE, INSERT ON dbo.ЖурналАудита TO роль_Бухгалтер;  -- журнал аудита неизменяем
GO

/* ---------- 1.3. Материально ответственное лицо (МОЛ) ----------
   Просмотр закреплённых ценностей и остатков, участие в инвентаризации. */
GRANT SELECT ON dbo.МатериальнаяЦенность TO роль_МОЛ;
GRANT SELECT ON dbo.ОстаткиМЦ            TO роль_МОЛ;
GRANT SELECT ON dbo.КатегорияМЦ          TO роль_МОЛ;
GRANT SELECT ON dbo.ЕдиницаИзмерения     TO роль_МОЛ;
GRANT SELECT ON dbo.Подразделение        TO роль_МОЛ;
GRANT SELECT ON dbo.МестоХранения        TO роль_МОЛ;
GRANT SELECT ON dbo.Инвентаризация       TO роль_МОЛ;
GRANT SELECT, INSERT, UPDATE ON dbo.СтрокаИнвентаризации TO роль_МОЛ;
GRANT EXECUTE ON dbo.usp_ОтчётОстаткиПоПодразделению     TO роль_МОЛ;
-- Запреты:
DENY SELECT ON dbo.Пользователь                        TO роль_МОЛ;
DENY INSERT, UPDATE, DELETE ON dbo.ДвижениеМЦ           TO роль_МОЛ;
DENY DELETE ON dbo.СтрокаИнвентаризации                 TO роль_МОЛ;
GO

/* ---------- 1.4. Аудитор: доступ только на чтение ---------- */
GRANT SELECT ON SCHEMA::dbo TO роль_Аудитор;
DENY  INSERT, UPDATE, DELETE ON SCHEMA::dbo TO роль_Аудитор;
-- Защита хеша пароля (запрет на уровне столбца):
DENY  SELECT ON dbo.Пользователь(Хеш_пароля) TO роль_Аудитор;
GO

/* ==================================================================
   2. АВТОРИЗАЦИЯ — ЛОГИНЫ И ПОЛЬЗОВАТЕЛИ
   ================================================================== */

-- 2.1. Логины уровня сервера (аутентификация SQL Server).
USE master;
GO
IF SUSER_ID(N'login_admin') IS NULL
    CREATE LOGIN login_admin WITH PASSWORD = N'Strong#Admin2026', CHECK_POLICY = ON;
IF SUSER_ID(N'login_buh') IS NULL
    CREATE LOGIN login_buh   WITH PASSWORD = N'Strong#Buh2026',   CHECK_POLICY = ON;
IF SUSER_ID(N'login_mol') IS NULL
    CREATE LOGIN login_mol   WITH PASSWORD = N'Strong#Mol2026',   CHECK_POLICY = ON;
IF SUSER_ID(N'login_audit') IS NULL
    CREATE LOGIN login_audit WITH PASSWORD = N'Strong#Audit2026', CHECK_POLICY = ON;
GO

-- 2.2. Пользователи базы данных, сопоставленные логинам.
USE [УчётМЦ];
GO
IF DATABASE_PRINCIPAL_ID(N'user_admin') IS NULL CREATE USER user_admin FOR LOGIN login_admin;
IF DATABASE_PRINCIPAL_ID(N'user_buh')   IS NULL CREATE USER user_buh   FOR LOGIN login_buh;
IF DATABASE_PRINCIPAL_ID(N'user_mol')   IS NULL CREATE USER user_mol   FOR LOGIN login_mol;
IF DATABASE_PRINCIPAL_ID(N'user_audit') IS NULL CREATE USER user_audit FOR LOGIN login_audit;
GO

-- 2.3. Включение пользователей в соответствующие роли.
ALTER ROLE роль_Администратор ADD MEMBER user_admin;
ALTER ROLE роль_Бухгалтер     ADD MEMBER user_buh;
ALTER ROLE роль_МОЛ           ADD MEMBER user_mol;
ALTER ROLE роль_Аудитор       ADD MEMBER user_audit;
GO

/* ==================================================================
   3. ПРОВЕРКА РАЗГРАНИЧЕНИЯ ПРАВ
   ================================================================== */

-- 3.1. Аудитор: чтение разрешено, изменение запрещено.
EXECUTE AS USER = N'user_audit';
    SELECT TOP 1 ИД_МЦ, Инвентарный_номер FROM dbo.МатериальнаяЦенность;  -- разрешено
    BEGIN TRY
        UPDATE dbo.ОстаткиМЦ SET Количество = Количество WHERE ИД_Остатка = 1;  -- запрещено
    END TRY
    BEGIN CATCH
        SELECT N'Аудитор' AS Роль, ERROR_MESSAGE() AS Сообщение;
    END CATCH
REVERT;
GO

-- 3.2. МОЛ: попытка прямой регистрации движения запрещена.
EXECUTE AS USER = N'user_mol';
    BEGIN TRY
        INSERT INTO dbo.ДвижениеМЦ (Тип_операции, ИД_МЦ, Количество, ИД_Подразделения_Куда, ИД_МОЛ)
        VALUES (N'приход', 1, 1, 2, 2);  -- запрещено DENY
    END TRY
    BEGIN CATCH
        SELECT N'МОЛ' AS Роль, ERROR_MESSAGE() AS Сообщение;
    END CATCH
REVERT;
GO

/* ==================================================================
   4. МОДЕЛЬ ВОССТАНОВЛЕНИЯ И РЕЗЕРВНОЕ КОПИРОВАНИЕ
   БД развёрнута в контейнере Docker (образ mcr.microsoft.com/mssql/server,
   Linux, редакция Developer), поэтому путь резервных копий — внутри
   контейнера: /var/opt/mssql/backup.
   Подготовка каталога в контейнере:
     docker exec -it <id_контейнера> mkdir -p /var/opt/mssql/backup
   Извлечение копии на хост после создания:
     docker cp <id_контейнера>:/var/opt/mssql/backup/УчётМЦ_Full.bak C:\Backup\
   Либо смонтировать том при запуске контейнера (-v C:\Backup:/var/opt/mssql/backup) —
   тогда копии сразу появляются на хосте, что удобно для автоматизации.
   ================================================================== */

-- 4.1. Полная модель восстановления (позволяет копировать журнал транзакций).
ALTER DATABASE [УчётМЦ] SET RECOVERY FULL;
GO

-- 4.2. Полная резервная копия (основа стратегии, выполняется еженедельно).
BACKUP DATABASE [УчётМЦ]
    TO DISK = N'/var/opt/mssql/backup/УчётМЦ_Full.bak'
    WITH INIT, FORMAT, NAME = N'УчётМЦ — полная копия', STATS = 10;
GO

-- 4.3. Разностная копия (ежедневно; содержит изменения с последней полной).
BACKUP DATABASE [УчётМЦ]
    TO DISK = N'/var/opt/mssql/backup/УчётМЦ_Diff.bak'
    WITH DIFFERENTIAL, INIT, NAME = N'УчётМЦ — разностная копия', STATS = 10;
GO

-- 4.4. Копия журнала транзакций (ежечасно; обеспечивает восстановление на момент времени).
BACKUP LOG [УчётМЦ]
    TO DISK = N'/var/opt/mssql/backup/УчётМЦ_Log.trn'
    WITH INIT, NAME = N'УчётМЦ — копия журнала';
GO

-- Вариант для экземпляра SQL Server на Windows (вне контейнера):
/*
BACKUP DATABASE [УчётМЦ] TO DISK = N'C:\Backup\УчётМЦ_Full.bak'
    WITH INIT, FORMAT, NAME = N'УчётМЦ — полная копия';
*/

-- 4.5. Проверка истории резервных копий.
SELECT TOP 10 database_name, type, backup_start_date, backup_finish_date
FROM msdb.dbo.backupset
WHERE database_name = N'УчётМЦ'
ORDER BY backup_start_date DESC;
GO

/* ==================================================================
   5. АВТОМАТИЗАЦИЯ КОПИРОВАНИЯ. SQL SERVER AGENT
   Доступность агента зависит от редакции:
     - SQL Server Express (используемая конфигурация) подсистему
       SQL Server Agent НЕ содержит ни на Windows, ни в образе для Linux;
       включить её нельзя;
     - в редакциях Developer/Standard/Enterprise агент доступен; в образе
       для Linux он по умолчанию выключен и включается при создании
       контейнера переменной окружения MSSQL_AGENT_ENABLED=true (или внутри
       контейнера: /opt/mssql/bin/mssql-conf set sqlagent.enabled true с
       последующим перезапуском контейнера).
   Поэтому в данной работе плановое копирование на Express реализовано
   средствами планировщика заданий операционной системы хоста.
   ================================================================== */

/* ---- 5.1. Реализация на SQL Server Express (планировщик ОС + sqlcmd) ----
   Команда копирования выполняется ВНУТРИ контейнера утилитой sqlcmd.
   В образе SQL Server 2022 путь к sqlcmd: /opt/mssql-tools18/bin/sqlcmd
   (ключ -C — доверие самоподписанному сертификату сервера). Одной строкой:

     docker exec <id_контейнера> /opt/mssql-tools18/bin/sqlcmd ^
       -S localhost -U sa -P "<пароль_sa>" -C ^
       -Q "BACKUP DATABASE [УчётМЦ] TO DISK = N'/var/opt/mssql/backup/УчётМЦ_Full.bak' WITH INIT, FORMAT;"

   При смонтированном томе (-v C:\Backup:/var/opt/mssql/backup) файл копии
   сразу появляется на хосте в C:\Backup.

   Планировщик заданий Windows (еженедельно, воскресенье, 02:00):
     1) сохранить команду из примера выше в файл C:\backup_uchetmc.cmd;
     2) зарегистрировать задание:
        schtasks /Create /TN "Backup_UchetMC" /TR "C:\backup_uchetmc.cmd" /SC WEEKLY /D SUN /ST 02:00

   На Linux-хосте — аналогично через cron (crontab -e):
     0 2 * * 0 docker exec <id> /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P '<пароль>' -C -Q "BACKUP DATABASE [УчётМЦ] TO DISK = N'/var/opt/mssql/backup/УчётМЦ_Full.bak' WITH INIT, FORMAT;"
*/

/* ---- 5.2. Справочно: эквивалентное задание SQL Server Agent ----
   Применимо в редакциях Developer/Standard, где агент доступен (на Linux —
   при MSSQL_AGENT_ENABLED=true). В Express блок не выполняется; приведён для
   полноты и теоретической части работы.

USE msdb;
GO
IF EXISTS (SELECT 1 FROM dbo.sysjobs WHERE name = N'Резервное копирование УчётМЦ')
    EXEC dbo.sp_delete_job @job_name = N'Резервное копирование УчётМЦ';
GO
EXEC dbo.sp_add_job  @job_name = N'Резервное копирование УчётМЦ',
     @owner_login_name = N'sa',
     @description = N'Плановое полное резервное копирование БД учёта МЦ';
EXEC dbo.sp_add_jobstep @job_name = N'Резервное копирование УчётМЦ',
     @step_name = N'Полная копия', @subsystem = N'TSQL', @database_name = N'УчётМЦ',
     @command = N'BACKUP DATABASE [УчётМЦ] TO DISK = N''/var/opt/mssql/backup/УчётМЦ_Full.bak'' WITH INIT;';
EXEC dbo.sp_add_schedule @schedule_name = N'Еженедельно Вс 02:00',
     @freq_type = 8, @freq_interval = 1, @freq_recurrence_factor = 1, @active_start_time = 020000;
EXEC dbo.sp_attach_schedule @job_name = N'Резервное копирование УчётМЦ',
     @schedule_name = N'Еженедельно Вс 02:00';
EXEC dbo.sp_add_jobserver @job_name = N'Резервное копирование УчётМЦ';
GO
*/

/* ---- 5.3. Безопасность планового копирования ----
   Принцип наименьших привилегий применяется независимо от способа запуска:
   - SQL Server Agent (где доступен): отдельная учётная запись службы с
     минимальными правами (не LocalSystem); для шагов вне T-SQL — прокси на
     основе учётных данных (credential); делегирование управления заданиями
     без прав sysadmin — через роли msdb (SQLAgentUserRole, SQLAgentReaderRole,
     SQLAgentOperatorRole); владелец задания — доверенный участник, прикладным
     ролям права на Agent не предоставляются;
   - контейнер и планировщик ОС (используемая конфигурация): контейнер
     запускается не от root; том для копий смонтирован с ограниченными правами;
     пароль sa и иные секреты передаются через переменные окружения либо
     механизм Docker secrets; задание планировщика выполняется от выделенной
     служебной учётной записи ОС.                                            */
