-- SQL Script для создания базы данных Translate
-- Использование: выполнить в SQL Server Management Studio или через sqlcmd

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Translate')
BEGIN
    CREATE DATABASE Translate;
END
GO

USE Translate;
GO

-- Таблица для словаря (пары английских-русских слов)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[WordPairs]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[WordPairs] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [EnglishWord] NVARCHAR(255) NOT NULL,
        [RussianWord] NVARCHAR(255) NOT NULL,
        [Frequency] INT NOT NULL DEFAULT 1,
        [Confidence] FLOAT NOT NULL DEFAULT 0.5,
        [CreatedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [LastUsedDate] DATETIME NULL,
        CONSTRAINT [UQ_WordPairs_English] UNIQUE ([EnglishWord])
    );
    
    CREATE INDEX [IX_WordPairs_EnglishWord] ON [dbo].[WordPairs] ([EnglishWord]);
    CREATE INDEX [IX_WordPairs_Frequency] ON [dbo].[WordPairs] ([Frequency] DESC);
END
GO

-- Таблица для истории переводов
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TranslationHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[TranslationHistory] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [OriginalText] NVARCHAR(MAX) NOT NULL,
        [TranslatedText] NVARCHAR(MAX) NOT NULL,
        [ProcessedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [FileName] NVARCHAR(500) NULL
    );
    
    CREATE INDEX [IX_TranslationHistory_ProcessedDate] ON [dbo].[TranslationHistory] ([ProcessedDate] DESC);
END
GO

-- Таблица для обработанных файлов
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ProcessedFiles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ProcessedFiles] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [FileName] NVARCHAR(500) NOT NULL,
        [FilePath] NVARCHAR(1000) NOT NULL,
        [ProcessedDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [WordCount] INT NOT NULL DEFAULT 0,
        CONSTRAINT [UQ_ProcessedFiles_FilePath] UNIQUE ([FilePath])
    );
    
    CREATE INDEX [IX_ProcessedFiles_ProcessedDate] ON [dbo].[ProcessedFiles] ([ProcessedDate] DESC);
END
GO

-- Таблица для изученных терминов (извлеченные из текстов слова)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LearnedTerms]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[LearnedTerms] (
        [Id] INT IDENTITY(1,1) PRIMARY KEY,
        [EnglishTerm] NVARCHAR(255) NOT NULL,
        [Context] NVARCHAR(MAX) NULL,
        [DiscoveredDate] DATETIME NOT NULL DEFAULT GETDATE(),
        [IsTranslated] BIT NOT NULL DEFAULT 0,
        [TranslationId] INT NULL,
        CONSTRAINT [FK_LearnedTerms_Translation] FOREIGN KEY ([TranslationId]) 
            REFERENCES [dbo].[WordPairs]([Id]) ON DELETE SET NULL
    );
    
    CREATE INDEX [IX_LearnedTerms_EnglishTerm] ON [dbo].[LearnedTerms] ([EnglishTerm]);
    CREATE INDEX [IX_LearnedTerms_IsTranslated] ON [dbo].[LearnedTerms] ([IsTranslated]);
END
GO

PRINT 'Database Translate created successfully!';
GO

