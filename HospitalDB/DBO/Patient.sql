CREATE TABLE [dbo].[Patient] (
    [PatientID]     INT            IDENTITY (1, 1) NOT NULL,
    [FullName]      VARCHAR (100)  NULL,
    [DateOfBirth]   DATE           NULL,
    [Sex]           VARCHAR (10)   NULL,
    [CivilStatus]   VARCHAR (20)   NULL,
    [Address]       VARCHAR (150)  NOT NULL,
    [ContactNumber] VARCHAR (20)   NOT NULL,
    [Age]           INT            NULL,
    [LastName]      NVARCHAR (50)  NULL,
    [FirstName]     NVARCHAR (50)  NULL,
    [MiddleName]    VARCHAR (50)   NULL,
    [Suffix]        VARCHAR (10)   NULL,
    [Weight]        DECIMAL (5, 2) NULL,
    [Height]        DECIMAL (5, 1) NULL,
    [IsUnconscious] BIT            CONSTRAINT [DF_Patient_IsUnconscious] DEFAULT ((0)) NOT NULL,
    [Allergies]     NVARCHAR (255) NULL,
    PRIMARY KEY CLUSTERED ([PatientID] ASC)
);


GO