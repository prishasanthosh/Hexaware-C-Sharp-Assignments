-- ============================================================================
-- Code-First Migration SQL Script: 20261224171500_InitialCreate
-- Generated equivalent of: dotnet ef migrations script --idempotent
-- ============================================================================

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261224171500_InitialCreate')
BEGIN
    CREATE TABLE [Courses] (
        [CourseId] int NOT NULL IDENTITY,
        [Code] nvarchar(20) NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [DurationHours] int NOT NULL,
        CONSTRAINT [PK_Courses] PRIMARY KEY ([CourseId])
    );

    CREATE TABLE [Learners] (
        [LearnerId] int NOT NULL IDENTITY,
        [FullName] nvarchar(120) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [JoinedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Learners] PRIMARY KEY ([LearnerId])
    );

    CREATE TABLE [Enrollments] (
        [EnrollmentId] int NOT NULL IDENTITY,
        [LearnerId] int NOT NULL,
        [CourseId] int NOT NULL,
        [ProgressPercent] decimal(5,2) NOT NULL,
        [EnrolledAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Enrollments] PRIMARY KEY ([EnrollmentId]),
        CONSTRAINT [FK_Enrollments_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([CourseId]) ON DELETE CASCADE,
        CONSTRAINT [FK_Enrollments_Learners_LearnerId] FOREIGN KEY ([LearnerId]) REFERENCES [Learners] ([LearnerId]) ON DELETE CASCADE
    );

    CREATE UNIQUE INDEX [IX_Courses_Code] ON [Courses] ([Code]);
    CREATE UNIQUE INDEX [IX_Learners_Email] ON [Learners] ([Email]);
    CREATE INDEX [IX_Enrollments_CourseId] ON [Enrollments] ([CourseId]);
    CREATE UNIQUE INDEX [IX_Enrollments_LearnerId_CourseId] ON [Enrollments] ([LearnerId], [CourseId]);

    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261224171500_InitialCreate', N'10.0.0');
END;
COMMIT;
GO
