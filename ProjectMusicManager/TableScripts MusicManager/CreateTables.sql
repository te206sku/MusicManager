CREATE TABLE [dbo].[MusicGroup] (
    [MusicGroupId] BIGINT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    [CreationYear] INT NOT NULL,
    [Country] NVARCHAR(100) NOT NULL,
    [HitParadePlace] INT NOT NULL,
    CONSTRAINT [PK_MusicGroup] PRIMARY KEY CLUSTERED ([MusicGroupId] ASC)
);
GO

CREATE TABLE [dbo].[Role] (
    [RoleId] BIGINT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Role] PRIMARY KEY CLUSTERED ([RoleId] ASC)
);
GO

CREATE TABLE [dbo].[Performer] (
    [PerformerId] BIGINT IDENTITY(1,1) NOT NULL,
    [Lastname] NVARCHAR(100) NOT NULL,
    [Firstname] NVARCHAR(100) NOT NULL,
    [BirthDate] DATETIME NOT NULL,
    [RoleId] BIGINT NULL,
    CONSTRAINT [PK_Performer] PRIMARY KEY CLUSTERED ([PerformerId] ASC),
    CONSTRAINT [FK_Performer_Role]
        FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Role]([RoleId])
);
GO

CREATE TABLE [dbo].[GroupMembership] (
    [GroupMembershipId] BIGINT IDENTITY(1,1) NOT NULL,
    [MusicGroupId] BIGINT NULL,
    [PerformerId] BIGINT NULL,
    [JoinDate] DATETIME NOT NULL,
    [LeaveDate] DATETIME NOT NULL,
    CONSTRAINT [PK_GroupMembership] PRIMARY KEY CLUSTERED ([GroupMembershipId] ASC),
    CONSTRAINT [FK_GroupMembership_MusicGroup]
        FOREIGN KEY ([MusicGroupId]) REFERENCES [dbo].[MusicGroup]([MusicGroupId]),
    CONSTRAINT [FK_GroupMembership_Performer]
        FOREIGN KEY ([PerformerId]) REFERENCES [dbo].[Performer]([PerformerId])
);
GO

CREATE TABLE [dbo].[Song] (
    [SongId] BIGINT IDENTITY(1,1) NOT NULL,
    [Title] NVARCHAR(200) NOT NULL,
    [Composer] NVARCHAR(150) NOT NULL,
    [TextAuthor] NVARCHAR(150) NOT NULL,
    [CreationDate] DATETIME NOT NULL,
    [MusicGroupId] BIGINT NULL,
    CONSTRAINT [PK_Song] PRIMARY KEY CLUSTERED ([SongId] ASC),
    CONSTRAINT [FK_Song_MusicGroup]
        FOREIGN KEY ([MusicGroupId]) REFERENCES [dbo].[MusicGroup]([MusicGroupId])
);
GO

CREATE TABLE [dbo].[Tour] (
    [TourId] BIGINT IDENTITY(1,1) NOT NULL,
    [ProgramName] NVARCHAR(150) NOT NULL,
    [MusicGroupId] BIGINT NULL,
    CONSTRAINT [PK_Tour] PRIMARY KEY CLUSTERED ([TourId] ASC),
    CONSTRAINT [FK_Tour_MusicGroup]
        FOREIGN KEY ([MusicGroupId]) REFERENCES [dbo].[MusicGroup]([MusicGroupId])
);
GO

CREATE TABLE [dbo].[City] (
    [CityId] BIGINT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(150) NOT NULL,
    CONSTRAINT [PK_City] PRIMARY KEY CLUSTERED ([CityId] ASC)
);
GO

CREATE TABLE [dbo].[TourStop] (
    [TourStopId] BIGINT IDENTITY(1,1) NOT NULL,
    [TourId] BIGINT NULL,
    [CityId] BIGINT NULL,
    [StartDate] DATETIME NOT NULL,
    [EndDate] DATETIME NOT NULL,
    [AverageTicketPrice] INT NOT NULL,
    [SoldTicketsCount] INT NOT NULL,
    CONSTRAINT [PK_TourStop] PRIMARY KEY CLUSTERED ([TourStopId] ASC),
    CONSTRAINT [FK_TourStop_Tour]
        FOREIGN KEY ([TourId]) REFERENCES [dbo].[Tour]([TourId]),
    CONSTRAINT [FK_TourStop_City]
        FOREIGN KEY ([CityId]) REFERENCES [dbo].[City]([CityId])
);
GO

CREATE TABLE [dbo].[TourSong] (
    [TourSongId] BIGINT IDENTITY(1,1) NOT NULL,
    [TourId] BIGINT NULL,
    [SongId] BIGINT NULL,
    CONSTRAINT [PK_TourSong] PRIMARY KEY CLUSTERED ([TourSongId] ASC),
    CONSTRAINT [FK_TourSong_Tour]
        FOREIGN KEY ([TourId]) REFERENCES [dbo].[Tour]([TourId]),
    CONSTRAINT [FK_TourSong_Song]
        FOREIGN KEY ([SongId]) REFERENCES [dbo].[Song]([SongId])
);
GO