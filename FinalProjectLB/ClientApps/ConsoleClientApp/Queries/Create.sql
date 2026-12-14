


-- Create Table Query for [RoleTBL]
-- 1- Admin (Administrator)
-- 2- Teacher (Teacher)
-- 3- Student (Student)
CREATE TABLE [dbo].[RoleTBL] (
    [Id]       INT        NOT NULL,
    [RoleName] NVARCHAR (13) NULL,
    CONSTRAINT [PK_RoleTBL] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO


--Create Table Query for UserTBL
CREATE TABLE [dbo].[UserTBL] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [Username]     NVARCHAR (50)  NOT NULL,
    [PasswordHash] NVARCHAR (255) NOT NULL,
    [Role]         INT            NOT NULL,
    [PersonId]     INT            NOT NULL,
    [IsActive]     BIT            DEFAULT ((1)) NOT NULL, -- Default value is 1 (Active)
    CONSTRAINT [PK_UserTBL] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_UserTBL_PersonId] UNIQUE NONCLUSTERED ([PersonId] ASC),
    CONSTRAINT [UQ_UserTBL_Username] UNIQUE NONCLUSTERED ([Username] ASC),
    CONSTRAINT [FK_UserTBL_RoleTBL] FOREIGN KEY ([Role]) REFERENCES [dbo].[RoleTBL] ([Id]),
    CONSTRAINT [FK_UserTBL_PersonTBL] FOREIGN KEY ([PersonId]) REFERENCES [dbo].[PersonTBL] ([Id])
);
GO

-- Create Table Query for PersonTBL
CREATE TABLE [dbo].[PersonTBL] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [FirstName]     NVARCHAR (50)  NOT NULL,
    [LastName]      NVARCHAR (50)  NOT NULL,
    [CityId]        INT            NOT NULL,
    [Phone]         NVARCHAR (255) NOT NULL,
    [Birthday]      DATE           NOT NULL DEFAULT (CONVERT(DATE, '2000-01-01')), --[Birthday] DATE NOT NULL DEFAULT '2000-01-01'
    [CreateAt]      DATETIME       DEFAULT (sysdatetime()) NOT NULL,
    [PhotoFileName] NVARCHAR (255) DEFAULT ('DefaultImg.png') NOT NULL,
    [Street]        NVARCHAR (50)  NOT NULL, 
    [HouseNumber]   INT            NOT NULL, 
    [ZipCode]       NVARCHAR (7)   NULL, 
    CONSTRAINT [PK_PersonTBL] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_PersonTBL_CityTBL] FOREIGN KEY ([CityId]) REFERENCES [dbo].[CityTBL] ([Id]),
    CONSTRAINT [CK_PersonTBL_ZipCode] CHECK ([ZipCode] IS NULL OR (LEN([ZipCode]) = 7 AND [ZipCode] NOT LIKE '%[^0-9]%'))
);
GO

-- Create Table Query for StudentTBL
CREATE TABLE [dbo].[StudentTBL] (
    [Id] INT NOT NULL,
    [LearnToDegreeId]  INT  NOT NULL,
    [StudentStatusId] INT  DEFAULT (1) NOT NULL, -- Default value is 1 (Candidate),
    [RegistrationDate] DATE DEFAULT (GETDATE()) NOT NULL,
    CONSTRAINT [PK_StudentTBL] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_StudentTBL_PersonTBL] FOREIGN KEY ([Id]) REFERENCES [dbo].[PersonTBL] ([Id]),
    CONSTRAINT [FK_StudentTBL_DegreeTBL] FOREIGN KEY ([LearnToDegreeId]) REFERENCES [dbo].[DegreeTBL] ([Id]),
    CONSTRAINT [FK_StudentTBL_StudentStatusTBL] FOREIGN KEY ([StudentStatusId]) REFERENCES [dbo].[StudentStatusTBL] ([Id])
    );
GO
--Create Table Query for UserTBL
CREATE TABLE [dbo].[UserTBL] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [Username]     NVARCHAR (50)  NOT NULL,
    [PasswordHash] NVARCHAR (255) NOT NULL,
    [Role]         INT            NOT NULL,
    [PersonId]     INT            NOT NULL,
    [IsActive]     BIT            DEFAULT ((1)) NOT NULL, -- Default value is 1 (Active)
    CONSTRAINT [PK_UserTBL] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_UserTBL_PersonId] UNIQUE NONCLUSTERED ([PersonId] ASC),
    CONSTRAINT [UQ_UserTBL_Username] UNIQUE NONCLUSTERED ([Username] ASC),
    CONSTRAINT [FK_UserTBL_RoleTBL] FOREIGN KEY ([Role]) REFERENCES [dbo].[RoleTBL] ([Id]),
    CONSTRAINT [FK_UserTBL_PersonTBL] FOREIGN KEY ([PersonId]) REFERENCES [dbo].[PersonTBL] ([Id])
);
GO
-- Create Table Query for AdminTBL
CREATE TABLE [dbo].[AdminTBL] (
    [Id]              INT           NOT NULL,
    [AppointmentDate] DATE          DEFAULT (GETDATE()) NOT NULL,
    [Department]      NVARCHAR (50) NOT NULL,
    CONSTRAINT [PK_AdminTBL] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_AdminTBL_PersonTBL] FOREIGN KEY ([Id]) REFERENCES [dbo].[PersonTBL] ([Id])
);
GO
