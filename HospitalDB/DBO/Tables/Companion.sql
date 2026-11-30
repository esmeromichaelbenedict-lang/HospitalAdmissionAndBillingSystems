CREATE TABLE [dbo].[Companion] (
    [CompanionID]   INT           IDENTITY (1, 1) NOT NULL,
    [PatientID]     INT           NOT NULL,
    [FullName]      VARCHAR (100) NOT NULL,
    [Relationship]  VARCHAR (50)  NULL,
    [ContactNumber] VARCHAR (20)  NULL,
    PRIMARY KEY CLUSTERED ([CompanionID] ASC),
    CONSTRAINT [FK_Companion_Patient] FOREIGN KEY ([PatientID]) REFERENCES [dbo].[Patient] ([PatientID]) ON DELETE CASCADE
);

