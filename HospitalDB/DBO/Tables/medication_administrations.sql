CREATE TABLE [dbo].[medication_administrations] (
    [administration_id]     INT      IDENTITY (1, 1) NOT NULL,
    [admission_medicine_id] INT      NOT NULL,
    [nurse_id]              INT      NOT NULL,
    [administered_datetime] DATETIME NOT NULL,
    [date_recorded]         DATETIME DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([administration_id] ASC),
    CONSTRAINT [FK_medadmin_admission_medicines] FOREIGN KEY ([admission_medicine_id]) REFERENCES [dbo].[admission_medicines] ([admission_medicine_id]),
    CONSTRAINT [FK_medadmin_nurses] FOREIGN KEY ([nurse_id]) REFERENCES [dbo].[nurses] ([nurse_id])
);

