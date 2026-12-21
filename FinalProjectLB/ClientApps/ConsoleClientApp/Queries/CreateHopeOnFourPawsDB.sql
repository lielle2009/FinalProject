CREATE TABLE RolesTbl (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL            -- Admin / Organization / User
);

CREATE TABLE OrgTypesTbl (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL            -- Nonprofit / Municipal kennel / Foster home
);

CREATE TABLE BreedsTbl (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE TemperamentsTbl (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL            -- Calm, Energetic, Good with kids...
);

CREATE TABLE AdoptionStatusesTbl (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL            -- Available / Pending / Adopted
);

CREATE TABLE InterestStatusesTbl (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL            -- New / In progress / Approved / Rejected
);

-- ===== tables that depend on the independent ones =====
CREATE TABLE UsersTbl (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Fname        NVARCHAR(50)  NOT NULL,
    Lname        NVARCHAR(50)  NOT NULL,
    Email        NVARCHAR(100) NOT NULL UNIQUE,
    [Password]   NVARCHAR(50)  NOT NULL,
    Phone        NVARCHAR(20)  NOT NULL,
    [Role]       INT NOT NULL FOREIGN KEY REFERENCES RolesTbl(Id),
    RegisterDate DATE NOT NULL
);

CREATE TABLE OrganizationsTbl (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Name       NVARCHAR(100) NOT NULL,
    OrgType    INT NOT NULL FOREIGN KEY REFERENCES OrgTypesTbl(Id),
    Phone      NVARCHAR(20)  NOT NULL,
    Email      NVARCHAR(100) NOT NULL,
    City       NVARCHAR(50)  NOT NULL,
    Address    NVARCHAR(100) NOT NULL,
    IsApproved BIT NOT NULL DEFAULT 0,    -- approved by the system admin
    Manager    INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id)
);

CREATE TABLE DogsTbl (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(50) NOT NULL,
    Breed        INT NOT NULL FOREIGN KEY REFERENCES BreedsTbl(Id),
    BirthDate    DATE NOT NULL,
    Gender       NVARCHAR(10) NOT NULL,   -- Male / Female
    Size         NVARCHAR(10) NOT NULL,   -- Small / Medium / Large
    Story        NVARCHAR(MAX) NOT NULL,
    IsVaccinated BIT NOT NULL DEFAULT 0,
    IsNeutered   BIT NOT NULL DEFAULT 0,
    Status       INT NOT NULL FOREIGN KEY REFERENCES AdoptionStatusesTbl(Id),
    Organization INT NOT NULL FOREIGN KEY REFERENCES OrganizationsTbl(Id),
    DateAdded    DATE NOT NULL
);

-- ===== link and activity tables =====
CREATE TABLE DogPhotosTbl (
    Id     INT IDENTITY(1,1) PRIMARY KEY,
    Dog    INT NOT NULL FOREIGN KEY REFERENCES DogsTbl(Id),
    Url    NVARCHAR(300) NOT NULL,
    IsMain BIT NOT NULL DEFAULT 0
);

CREATE TABLE DogTemperamentsTbl (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Dog         INT NOT NULL FOREIGN KEY REFERENCES DogsTbl(Id),
    Temperament INT NOT NULL FOREIGN KEY REFERENCES TemperamentsTbl(Id)
);

CREATE TABLE FavoritesTbl (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    [User]    INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id),
    Dog       INT NOT NULL FOREIGN KEY REFERENCES DogsTbl(Id),
    AddedDate DATE NOT NULL
);

CREATE TABLE InterestFormsTbl (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    [User]        INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id),
    Dog           INT NOT NULL FOREIGN KEY REFERENCES DogsTbl(Id),
    FormDate      DATE NOT NULL,
    Message       NVARCHAR(MAX) NOT NULL,
    Phone         NVARCHAR(20)  NOT NULL,
    HasExperience BIT NOT NULL DEFAULT 0,
    HasOtherPets  BIT NOT NULL DEFAULT 0,
    Status        INT NOT NULL FOREIGN KEY REFERENCES InterestStatusesTbl(Id)
);

CREATE TABLE CommentsTbl (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    [User]      INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id),
    Dog         INT NOT NULL FOREIGN KEY REFERENCES DogsTbl(Id),
    Content     NVARCHAR(MAX) NOT NULL,
    CommentDate DATETIME NOT NULL,
    IsQuestion  BIT NOT NULL DEFAULT 0,
    IsHidden    BIT NOT NULL DEFAULT 0    -- hidden by the system admin
);

CREATE TABLE SuccessStoriesTbl (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    [User]     INT NOT NULL FOREIGN KEY REFERENCES UsersTbl(Id),
    Dog        INT NOT NULL FOREIGN KEY REFERENCES DogsTbl(Id),
    Title      NVARCHAR(100) NOT NULL,
    Content    NVARCHAR(MAX) NOT NULL,
    StoryDate  DATE NOT NULL,
    IsApproved BIT NOT NULL DEFAULT 0
);
