IF DB_ID('AppointmentBookingDb') IS NULL
BEGIN
    CREATE DATABASE AppointmentBookingDb;
END
GO

USE AppointmentBookingDb;
GO

IF OBJECT_ID('dbo.Appointments', 'U') IS NOT NULL DROP TABLE dbo.Appointments;
IF OBJECT_ID('dbo.AppointmentSlots', 'U') IS NOT NULL DROP TABLE dbo.AppointmentSlots;
IF OBJECT_ID('dbo.Doctors', 'U') IS NOT NULL DROP TABLE dbo.Doctors;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users
(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    Role NVARCHAR(50) NOT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE dbo.Doctors
(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(100) NOT NULL,
    Specialty NVARCHAR(100) NOT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE dbo.AppointmentSlots
(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    DoctorId UNIQUEIDENTIFIER NOT NULL,
    SlotTime DATETIME NOT NULL,
    IsBooked BIT NOT NULL DEFAULT 0,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_AppointmentSlots_Doctors FOREIGN KEY (DoctorId) REFERENCES dbo.Doctors(Id)
);
GO

CREATE TABLE dbo.Appointments
(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    DoctorId UNIQUEIDENTIFIER NOT NULL,
    SlotId UNIQUEIDENTIFIER NOT NULL UNIQUE,
    CONSTRAINT FK_Appointments_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
    CONSTRAINT FK_Appointments_Doctors FOREIGN KEY (DoctorId) REFERENCES dbo.Doctors(Id),
    CONSTRAINT FK_Appointments_Slots FOREIGN KEY (SlotId) REFERENCES dbo.AppointmentSlots(Id)
);
GO

IF OBJECT_ID('dbo.sp_GetUserByUsername', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetUserByUsername;
GO
CREATE PROCEDURE dbo.sp_GetUserByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Username, PasswordHash, Role
    FROM dbo.Users
    WHERE Username = @Username
      AND IsDeleted = 0;
END
GO

IF OBJECT_ID('dbo.sp_AddDoctor', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_AddDoctor;
GO
CREATE PROCEDURE dbo.sp_AddDoctor
    @Name NVARCHAR(100),
    @Specialty NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Doctors (Name, Specialty)
    VALUES (@Name, @Specialty);
END
GO

IF OBJECT_ID('dbo.usp_AddUser', 'P') IS NOT NULL DROP PROCEDURE dbo.usp_AddUser;
GO
CREATE PROCEDURE dbo.usp_AddUser
    @loginame NVARCHAR(100),
    @PasswordHash NVARCHAR(200),
    @Role NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Users (Username, PasswordHash, Role)
    VALUES (@loginame, @PasswordHash, @Role);
END
GO

IF OBJECT_ID('dbo.sp_GetDoctors', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetDoctors;
GO
CREATE PROCEDURE dbo.sp_GetDoctors
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, Specialty
    FROM dbo.Doctors
    WHERE IsDeleted = 0
    ORDER BY Name;
END
GO

IF OBJECT_ID('dbo.sp_DeleteDoctor', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_DeleteDoctor;
GO
CREATE PROCEDURE dbo.sp_DeleteDoctor
    @Id UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Doctors
    SET IsDeleted = 1
    WHERE Id = @Id;
END
GO

IF OBJECT_ID('dbo.sp_CreateSlot', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CreateSlot;
GO
CREATE PROCEDURE dbo.sp_CreateSlot
    @DoctorId UNIQUEIDENTIFIER,
    @SlotTime DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AppointmentSlots (DoctorId, SlotTime)
    VALUES (@DoctorId, @SlotTime);
END
GO

IF OBJECT_ID('dbo.sp_BookAppointment', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_BookAppointment;
GO
CREATE PROCEDURE dbo.sp_BookAppointment
    @UserId UNIQUEIDENTIFIER,
    @SlotId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRAN;

    DECLARE @DoctorId UNIQUEIDENTIFIER;
    DECLARE @IsBooked BIT;
    DECLARE @IsDeleted BIT;

    SELECT
        @DoctorId = DoctorId,
        @IsBooked = IsBooked,
        @IsDeleted = IsDeleted
    FROM dbo.AppointmentSlots
    WHERE Id = @SlotId;

    IF @DoctorId IS NULL
    BEGIN
        ROLLBACK;
        RAISERROR('Slot not found', 16, 1);
        RETURN;
    END

    IF @IsDeleted = 1
    BEGIN
        ROLLBACK;
        RAISERROR('Slot is deleted', 16, 1);
        RETURN;
    END

    IF @IsBooked = 1
    BEGIN
        ROLLBACK;
        RAISERROR('Slot already booked', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.Appointments (UserId, DoctorId, SlotId)
    VALUES (@UserId, @DoctorId, @SlotId);

    UPDATE dbo.AppointmentSlots
    SET IsBooked = 1
    WHERE Id = @SlotId;

    COMMIT;
END
GO

IF OBJECT_ID('dbo.sp_GetDoctorSchedule', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetDoctorSchedule;
GO
CREATE PROCEDURE dbo.sp_GetDoctorSchedule
    @DoctorId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.Id AS SlotId,
        s.SlotTime,
        s.IsBooked,
        a.Id AS AppointmentId,
        u.Username AS PatientUsername
    FROM dbo.AppointmentSlots s
    LEFT JOIN dbo.Appointments a ON a.SlotId = s.Id
    LEFT JOIN dbo.Users u ON u.Id = a.UserId
    WHERE s.DoctorId = @DoctorId
      AND s.IsDeleted = 0
    ORDER BY s.SlotTime;
END
GO

INSERT INTO dbo.Users (Username, PasswordHash, Role)
VALUES ('admin', '123456', 'Admin');
GO

INSERT INTO dbo.Doctors (Name, Specialty)
VALUES ('Dr. Sharma', 'Cardiologist');
GO

DECLARE @DoctorId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM dbo.Doctors ORDER BY Name);
INSERT INTO dbo.AppointmentSlots (DoctorId, SlotTime)
VALUES (@DoctorId, DATEADD(DAY, 1, GETDATE()));
GO
